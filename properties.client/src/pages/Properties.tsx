import React, { useState, useCallback, useEffect, useRef } from 'react';
import {
    Container,
    Typography,
    CircularProgress,
    Alert,
    Box,
    Button,
    Card,
    CardContent,
    CardActions,
    IconButton,
    Dialog,
    DialogTitle,
    DialogContent,
    DialogActions,
    Snackbar,
    Pagination,
    FormControl,
    InputLabel,
    Select,
    MenuItem,
    Chip,
    Avatar,
    CardMedia
} from '@mui/material';
import {
    Add as AddIcon,
    Edit as EditIcon,
    Delete as DeleteIcon,
    Refresh as RefreshIcon,
    History as HistoryIcon,
    Photo as PhotoIcon
} from '@mui/icons-material';
import { useFilters } from '../hooks/useFilters';
import PropertyFilters from '../components/filters/PropertyFilters';
import PropertyDialog from '../components/dialogs/PropertyDialog';
import PropertyTracesDialog from '../components/dialogs/PropertyTracesDialog';
import { 
    fetchProperties, 
    deleteProperty, 
    createProperty, 
    updateProperty
} from '../services/properties';
import {
    fetchPropertyImages,
    addPropertyImage,
    deletePropertyImage
} from '../services/propertyImages';
import type { Property } from '../types';
import type { PropertyFilter, PaginatedResponse } from '../types/filters';

const Properties: React.FC = () => {
    const [paginatedData, setPaginatedData] = useState<PaginatedResponse<Property>>({
        data: [],
        totalCount: 0,
        page: 1,
        limit: 10,
        totalPages: 0
    });
    const [loading, setLoading] = useState(false);
    const [error, setError] = useState<string | null>(null);
    const [isInitialized, setIsInitialized] = useState(false);
    
    const [createModalOpen, setCreateModalOpen] = useState(false);
    const [editModalOpen, setEditModalOpen] = useState(false);
    const [tracesModalOpen, setTracesModalOpen] = useState(false);
    const [editingProperty, setEditingProperty] = useState<Property | null>(null);
    const [selectedProperty, setSelectedProperty] = useState<Property | null>(null);
    const [modalLoading, setModalLoading] = useState(false);
    
    const [deleteDialogOpen, setDeleteDialogOpen] = useState(false);
    const [propertyToDelete, setPropertyToDelete] = useState<Property | null>(null);
    
    const [snackbarOpen, setSnackbarOpen] = useState(false);
    const [snackbarMessage, setSnackbarMessage] = useState('');

    const loadingRef = useRef(false);
    const abortControllerRef = useRef<AbortController | null>(null);
    const imagesCacheRef = useRef<Map<string, any[]>>(new Map());
    const searchTimeoutRef = useRef<NodeJS.Timeout | null>(null);

    const initialFilters: PropertyFilter = {
        page: 1,
        limit: 10,
        sortBy: 'name',
        sortOrder: 'asc'
    };

    const { filters, updateFilter, resetFilters, setIsLoading } = useFilters({
        initialFilters
    });

    const loadProperties = useCallback(async (searchFilters?: PropertyFilter) => {
        if (loadingRef.current) {
            return;
        }

        if (abortControllerRef.current) {
            abortControllerRef.current.abort();
        }

        loadingRef.current = true;
        abortControllerRef.current = new AbortController();
        
        const filtersToUse = searchFilters || filters;
        setLoading(true);
        setError(null);
        setIsLoading(true);

        try {
            const response = await fetchProperties(filtersToUse);
            
            if (abortControllerRef.current.signal.aborted) {
                return;
            }

            if (response.success) {
                let propertiesData: Property[] = [];
                let paginatedResult: PaginatedResponse<Property>;

                if (response.data && typeof response.data === 'object' && 'data' in response.data) {
                    paginatedResult = response.data as PaginatedResponse<Property>;
                    propertiesData = paginatedResult.data;
                } else {
                    propertiesData = response.data as Property[];
                    paginatedResult = {
                        data: propertiesData,
                        totalCount: propertiesData.length,
                        page: filtersToUse.page || 1,
                        limit: filtersToUse.limit || 10,
                        totalPages: Math.ceil(propertiesData.length / (filtersToUse.limit || 10))
                    };
                }

                const propertiesWithImages = await Promise.all(
                    propertiesData.map(async (property) => {
                        try {
                            const cachedImages = imagesCacheRef.current.get(property.id);
                            if (cachedImages) {
                                return {
                                    ...property,
                                    images: cachedImages
                                };
                            }
                            
                            if (abortControllerRef.current?.signal.aborted) {
                                throw new Error('Request cancelled');
                            }

                            const imagesResponse = await fetchPropertyImages(property.id);
                            const images = imagesResponse.success ? imagesResponse.data : [];
                            
                            imagesCacheRef.current.set(property.id, images);
                            
                            return {
                                ...property,
                                images: images
                            };
                        } catch (error) {
                            if (error instanceof Error && error.message === 'Request cancelled') {
                                throw error;
                            }
                            console.error(`Error loading images for property ${property.id}:`, error);
                            return {
                                ...property,
                                images: []
                            };
                        }
                    })
                );

                if (abortControllerRef.current?.signal.aborted) {
                    return;
                }

                const finalResult = {
                    ...paginatedResult,
                    data: propertiesWithImages
                };

                setPaginatedData(finalResult);
            } else {
                setError(response.message || 'Failed to fetch properties');
            }
        } catch (err: any) {
            if (err.name === 'AbortError' || err.message === 'Request cancelled') {
                console.log('Request was cancelled');
                return;
            }
            setError(err.message || 'An unexpected error occurred');
            console.error('Error in loadProperties:', err);
        } finally {
            loadingRef.current = false;
            setLoading(false);
            setIsLoading(false);
        }
    }, []);

    const handleSearch = useCallback(() => {
        updateFilter('page', 1);
    }, [updateFilter]);

    const handleRefresh = useCallback(() => {
        imagesCacheRef.current.clear();
        loadProperties(filters);
    }, [loadProperties, filters]);

    const handleCreateClick = () => {
        setCreateModalOpen(true);
    };

    const handleEditClick = (property: Property) => {
        setEditingProperty(property);
        setEditModalOpen(true);
    };

    const handleTracesClick = (property: Property) => {
        setSelectedProperty(property);
        setTracesModalOpen(true);
    };

    const handleCreateSubmit = async (propertyData: Omit<Property, 'id'>, newImages: File[]) => {
        setModalLoading(true);
        try {
            const response = await createProperty(propertyData);
            if (response.success) {
                if (newImages.length > 0) {
                    const imagePromises = newImages.map(imageFile => {
                        return new Promise<void>((resolve, reject) => {
                            const reader = new FileReader();
                            reader.onload = async () => {
                                try {
                                    await addPropertyImage({
                                        idProperty: response.data.id,
                                        file: reader.result as string,
                                        enabled: true
                                    });
                                    resolve();
                                } catch (error) {
                                    reject(error);
                                }
                            };
                            reader.onerror = reject;
                            reader.readAsDataURL(imageFile);
                        });
                    });

                    await Promise.all(imagePromises);
                }
                
                setSnackbarMessage('Property created successfully');
                setSnackbarOpen(true);
                setCreateModalOpen(false);
                
                imagesCacheRef.current.clear();
                await loadProperties(filters);
            } else {
                throw new Error(response.message || 'Failed to create property');
            }
        } catch (error: any) {
            setError(error.message || 'Failed to create property');
        } finally {
            setModalLoading(false);
        }
    };

    const handleEditSubmit = async (propertyData: Omit<Property, 'id'>, newImages: File[], deletedImageIds: string[]) => {
        if (!editingProperty) return;
        
        setModalLoading(true);
        try {
            const response = await updateProperty(editingProperty.id, propertyData);
            if (response.success) {
                if (deletedImageIds.length > 0) {
                    const deletePromises = deletedImageIds.map(imageId => 
                        deletePropertyImage(imageId).catch(error => {
                            console.error(`Failed to delete image ${imageId}:`, error);
                            return null;
                        })
                    );
                    await Promise.all(deletePromises);
                }

                if (newImages.length > 0) {
                    console.log('Adding new images:', newImages.length);
                    const addPromises = newImages.map(imageFile => {
                        return new Promise<void>((resolve, reject) => {
                            const reader = new FileReader();
                            reader.onload = async () => {
                                try {
                                    await addPropertyImage({
                                        idProperty: editingProperty.id,
                                        file: reader.result as string,
                                        enabled: true
                                    });
                                    resolve();
                                } catch (error) {
                                    console.error('Failed to add image:', error);
                                    reject(error);
                                }
                            };
                            reader.onerror = reject;
                            reader.readAsDataURL(imageFile);
                        });
                    });

                    await Promise.all(addPromises);
                }
                
                setSnackbarMessage('Property updated successfully');
                setSnackbarOpen(true);
                setEditModalOpen(false);
                setEditingProperty(null);
                
                imagesCacheRef.current.delete(editingProperty.id);
                await loadProperties(filters);
            } else {
                throw new Error(response.message || 'Failed to update property');
            }
        } catch (error: any) {
            setError(error.message || 'Failed to update property');
        } finally {
            setModalLoading(false);
        }
    };

    const handleCreateCancel = () => {
        setCreateModalOpen(false);
    };

    const handleEditCancel = () => {
        setEditModalOpen(false);
        setEditingProperty(null);
    };

    const handleTracesCancel = () => {
        setTracesModalOpen(false);
        setSelectedProperty(null);
    };

    const handleDeleteClick = (property: Property) => {
        setPropertyToDelete(property);
        setDeleteDialogOpen(true);
    };

    const handleDeleteConfirm = async () => {
        if (!propertyToDelete) return;

        setLoading(true);
        try {
            const response = await deleteProperty(propertyToDelete.id);
            if (response.success) {
                setSnackbarMessage('Property deleted successfully');
                setSnackbarOpen(true);
                
                imagesCacheRef.current.delete(propertyToDelete.id);
                
                const remainingItems = paginatedData.totalCount - 1;
                const currentPage = paginatedData.page;
                const itemsPerPage = paginatedData.limit;
                const newTotalPages = Math.ceil(remainingItems / itemsPerPage);
                
                if (currentPage > newTotalPages && newTotalPages > 0) {
                    updateFilter('page', newTotalPages);
                } else {
                    await loadProperties(filters);
                }
            } else {
                setError(response.message || 'Failed to delete property');
            }
        } catch (err: any) {
            setError(err.message || 'Failed to delete property');
        } finally {
            setLoading(false);
            setDeleteDialogOpen(false);
            setPropertyToDelete(null);
        }
    };

    const handleDeleteCancel = () => {
        setDeleteDialogOpen(false);
        setPropertyToDelete(null);
    };

    const handlePageChange = (newPage: number) => {
        updateFilter('page', newPage);
    };

    const handleLimitChange = (event: any) => {
        const newLimit = event.target.value as number;
        updateFilter('limit', newLimit);
        updateFilter('page', 1);
    };

    useEffect(() => {
        if (searchTimeoutRef.current) {
            clearTimeout(searchTimeoutRef.current);
        }

        if (!isInitialized) {
            setIsInitialized(true);
            loadProperties(initialFilters);
        } else {
            
            const isPaginationChange = 
                filters.page !== 1 || 
                filters.limit !== initialFilters.limit || 
                filters.sortBy !== initialFilters.sortBy || 
                filters.sortOrder !== initialFilters.sortOrder;

            if (isPaginationChange) {
                loadProperties(filters);
            } else {
                searchTimeoutRef.current = setTimeout(() => {
                    loadProperties(filters);
                }, 500);
            }
        }
        
        return () => {
            if (abortControllerRef.current) {
                abortControllerRef.current.abort();
            }
            if (searchTimeoutRef.current) {
                clearTimeout(searchTimeoutRef.current);
            }
        };
    }, [
        filters.page, 
        filters.limit, 
        filters.sortBy, 
        filters.sortOrder,

        filters.search, 
        filters.name, 
        filters.address, 
        filters.codeInternal, 
        filters.ownerId,
        filters.priceFrom, 
        filters.priceTo, 
        filters.yearFrom, 
        filters.yearTo, 
        filters.hasImages,
        
        isInitialized, 
        loadProperties
    ]);

    const handleSnackbarClose = () => {
        setSnackbarOpen(false);
        setSnackbarMessage('');
    };

    const formatPrice = (price: number) => {
        return new Intl.NumberFormat('en-US', {
            style: 'currency',
            currency: 'USD'
        }).format(price);
    };

    const { data: properties, totalCount, page, limit, totalPages } = paginatedData;

    return (
        <Container maxWidth="lg">
            <Box sx={{ py: 3 }}>
                <Box sx={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', mb: 3 }}>
                    <Typography variant="h4" component="h1">
                        Properties ({totalCount})
                    </Typography>
                    <Box sx={{ display: 'flex', gap: 1 }}>
                        <Button
                            variant="outlined"
                            startIcon={<RefreshIcon />}
                            onClick={handleRefresh}
                            disabled={loading}
                        >
                            Refresh
                        </Button>
                        <Button
                            variant="contained"
                            startIcon={<AddIcon />}
                            onClick={handleCreateClick}
                        >
                            Add Property
                        </Button>
                    </Box>
                </Box>

                <PropertyFilters
                    filters={filters}
                    onFilterChange={updateFilter}
                    onClearFilters={resetFilters}
                    onSearch={handleSearch}
                    isLoading={loading}
                />

                {error && (
                    <Alert severity="error" sx={{ mb: 2 }}>
                        {error}
                        <Button onClick={handleRefresh} size="small" sx={{ ml: 2 }}>
                            Retry
                        </Button>
                    </Alert>
                )}

                {loading ? (
                    <Box display="flex" justifyContent="center" mt={4}>
                        <CircularProgress />
                    </Box>
                ) : properties && properties.length > 0 ? (
                    <>
                        <Box sx={{ display: 'flex', flexWrap: 'wrap', mx: -1.5, mb: 3 }}>
                            {properties.map((property) => (
                                <Box sx={{ width: { xs: '100%', sm: '50%', lg: '33.33%' }, p: 1.5 }} key={property.id}>
                                    <Card sx={{ height: '100%', display: 'flex', flexDirection: 'column' }}>
                                        {property.images && property.images.length > 0 ? (
                                            <CardMedia
                                                component="img"
                                                height="200"
                                                image={property.images[0].file}
                                                alt={property.name}
                                                sx={{ objectFit: 'cover' }}
                                            />
                                        ) : (
                                            <Box
                                                sx={{
                                                    height: 200,
                                                    display: 'flex',
                                                    alignItems: 'center',
                                                    justifyContent: 'center',
                                                    bgcolor: 'grey.200'
                                                }}
                                            >
                                                <PhotoIcon sx={{ fontSize: 60, color: 'grey.400' }} />
                                            </Box>
                                        )}
                                        
                                        <CardContent sx={{ flexGrow: 1 }}>
                                            <Typography variant="h6" component="h2" gutterBottom>
                                                {property.name}
                                            </Typography>
                                            
                                            <Typography color="text.secondary" gutterBottom>
                                                {property.address}
                                            </Typography>
                                            
                                            <Typography variant="h6" color="primary" gutterBottom>
                                                {formatPrice(property.price)}
                                            </Typography>
                                            
                                            <Box sx={{ display: 'flex', gap: 1, mb: 1, flexWrap: 'wrap' }}>
                                                <Chip 
                                                    label={`Code: ${property.codeInternal}`} 
                                                    size="small" 
                                                    variant="outlined" 
                                                />
                                                <Chip 
                                                    label={`Year: ${property.year}`} 
                                                    size="small" 
                                                    variant="outlined" 
                                                />
                                            </Box>
                                            
                                            {property.owner && (
                                                <Box sx={{ display: 'flex', alignItems: 'center', mt: 1 }}>
                                                    <Avatar 
                                                        src={property.owner.photo} 
                                                        sx={{ width: 24, height: 24, mr: 1 }}
                                                    >
                                                        {property.owner.name.charAt(0)}
                                                    </Avatar>
                                                    <Typography variant="body2" color="text.secondary">
                                                        {property.owner.name}
                                                    </Typography>
                                                </Box>
                                            )}
                                            
                                            {property.images && property.images.length > 1 && (
                                                <Typography variant="caption" color="text.secondary">
                                                    +{property.images.length - 1} more images
                                                </Typography>
                                            )}
                                        </CardContent>
                                        
                                        <CardActions>
                                            <IconButton
                                                size="small"
                                                color="primary"
                                                onClick={() => handleEditClick(property)}
                                                title="Edit Property"
                                            >
                                                <EditIcon />
                                            </IconButton>
                                            <IconButton
                                                size="small"
                                                color="info"
                                                onClick={() => handleTracesClick(property)}
                                                title="View History"
                                            >
                                                <HistoryIcon />
                                            </IconButton>
                                            <IconButton
                                                size="small"
                                                color="error"
                                                onClick={() => handleDeleteClick(property)}
                                                title="Delete Property"
                                            >
                                                <DeleteIcon />
                                            </IconButton>
                                        </CardActions>
                                    </Card>
                                </Box>
                            ))}
                        </Box>

                        {totalPages > 1 && (
                            <Box sx={{ 
                                display: 'flex', 
                                justifyContent: 'space-between', 
                                alignItems: 'center', 
                                mt: 3,
                                flexWrap: 'wrap',
                                gap: 2
                            }}>
                                <FormControl size="small" sx={{ minWidth: 120 }}>
                                    <InputLabel>Items per page</InputLabel>
                                    <Select
                                        value={limit}
                                        onChange={handleLimitChange}
                                        label="Items per page"
                                    >
                                        <MenuItem value={5}>5</MenuItem>
                                        <MenuItem value={10}>10</MenuItem>
                                        <MenuItem value={25}>25</MenuItem>
                                        <MenuItem value={50}>50</MenuItem>
                                    </Select>
                                </FormControl>

                                <Box sx={{ display: 'flex', alignItems: 'center', gap: 2 }}>
                                    <Typography variant="body2" color="text.secondary">
                                        Page {page} of {totalPages} ({totalCount} total items)
                                    </Typography>
                                    <Pagination
                                        count={totalPages}
                                        page={page}
                                        onChange={(_, newPage) => handlePageChange(newPage)}
                                        color="primary"
                                        showFirstButton
                                        showLastButton
                                        disabled={loading}
                                    />
                                </Box>
                            </Box>
                        )}
                    </>
                ) : (
                    <Box textAlign="center" py={4}>
                        <Typography variant="h6" color="text.secondary">
                            No properties found
                        </Typography>
                        <Button
                            variant="contained"
                            startIcon={<AddIcon />}
                            sx={{ mt: 2 }}
                            onClick={handleCreateClick}
                        >
                            Add First Property
                        </Button>
                    </Box>
                )}
            </Box>

            {/* Create Property Dialog */}
            <PropertyDialog
                open={createModalOpen}
                onClose={handleCreateCancel}
                onSubmit={handleCreateSubmit}
                isLoading={modalLoading}
                title="Create New Property"
            />

            {/* Edit Property Dialog */}
            <PropertyDialog
                open={editModalOpen}
                onClose={handleEditCancel}
                onSubmit={handleEditSubmit}
                property={editingProperty}
                isLoading={modalLoading}
                title="Edit Property"
            />

            {/* Property Traces Dialog */}
            <PropertyTracesDialog
                open={tracesModalOpen}
                onClose={handleTracesCancel}
                property={selectedProperty}
            />

            {/* Delete Confirmation Dialog */}
            <Dialog open={deleteDialogOpen} onClose={handleDeleteCancel}>
                <DialogTitle>Confirm Delete</DialogTitle>
                <DialogContent>
                    Are you sure you want to delete "{propertyToDelete?.name}"? This action cannot be undone.
                </DialogContent>
                <DialogActions>
                    <Button onClick={handleDeleteCancel} color="primary">
                        Cancel
                    </Button>
                    <Button 
                        onClick={handleDeleteConfirm} 
                        color="error" 
                        variant="contained"
                        disabled={loading}
                    >
                        Delete
                    </Button>
                </DialogActions>
            </Dialog>

            {/* Success/Error Snackbar */}
            <Snackbar
                open={snackbarOpen}
                autoHideDuration={6000}
                onClose={handleSnackbarClose}
                message={snackbarMessage}
            />
        </Container>
    );
};

export default Properties;