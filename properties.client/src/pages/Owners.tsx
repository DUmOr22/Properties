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
    Avatar
} from '@mui/material';
import {
    Add as AddIcon,
    Edit as EditIcon,
    Delete as DeleteIcon,
    Refresh as RefreshIcon
} from '@mui/icons-material';
import { useFilters } from '../hooks/useFilters';
import OwnerFilters from '../components/filters/OwnerFilters';
import OwnerDialog from '../components/dialogs/OwnerDialog';
import { fetchOwners, deleteOwner, createOwner, updateOwner } from '../services/owners';
import type { Owner } from '../types';
import type { OwnerFilter, PaginatedResponse } from '../types/filters';

const Owners: React.FC = () => {
    const [paginatedData, setPaginatedData] = useState<PaginatedResponse<Owner>>({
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
    const [editingOwner, setEditingOwner] = useState<Owner | null>(null);
    const [modalLoading, setModalLoading] = useState(false);
    
    const [deleteDialogOpen, setDeleteDialogOpen] = useState(false);
    const [ownerToDelete, setOwnerToDelete] = useState<Owner | null>(null);
    
    const [snackbarOpen, setSnackbarOpen] = useState(false);
    const [snackbarMessage, setSnackbarMessage] = useState('');

    const loadingRef = useRef(false);
    const abortControllerRef = useRef<AbortController | null>(null);
    const searchTimeoutRef = useRef<NodeJS.Timeout | null>(null);

    const initialFilters: OwnerFilter = {
        page: 1,
        limit: 10,
        sortBy: 'name',
        sortOrder: 'asc'
    };

    const { filters, updateFilter, resetFilters, setIsLoading } = useFilters({
        initialFilters
    });

    const loadOwners = useCallback(async (searchFilters?: OwnerFilter) => {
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
            const response = await fetchOwners(filtersToUse);
            
            if (abortControllerRef.current.signal.aborted) {
                return;
            }

            if (response.success) {
                let paginatedResult: PaginatedResponse<Owner>;

                if (response.data && typeof response.data === 'object' && 'data' in response.data) {
                    paginatedResult = response.data as PaginatedResponse<Owner>;
                } else {
                    const owners = response.data as Owner[];
                    paginatedResult = {
                        data: owners,
                        totalCount: owners.length,
                        page: filtersToUse.page || 1,
                        limit: filtersToUse.limit || 10,
                        totalPages: Math.ceil(owners.length / (filtersToUse.limit || 10))
                    };
                }

                setPaginatedData(paginatedResult);
            } else {
                setError(response.message || 'Failed to fetch owners');
            }
        } catch (err: any) {
            if (err.name === 'AbortError' || err.message === 'Request cancelled') {
                return;
            }
            setError(err.message || 'An unexpected error occurred');
        } finally {
            loadingRef.current = false;
            setLoading(false);
            setIsLoading(false);
        }
    }, []);

    const handleSearch = useCallback(() => {
        loadOwners(filters);
        updateFilter('page', 1);
    }, [updateFilter]);

    const handleRefresh = useCallback(() => {
        loadOwners(filters);
    }, [loadOwners, filters]);

    const handleCreateClick = () => {
        setCreateModalOpen(true);
    };

    const handleEditClick = (owner: Owner) => {
        setEditingOwner(owner);
        setEditModalOpen(true);
    };

    const handleCreateSubmit = async (ownerData: Omit<Owner, 'id'>) => {
        setModalLoading(true);
        try {
            const response = await createOwner(ownerData);
            if (response.success) {
                setSnackbarMessage('Owner created successfully');
                setSnackbarOpen(true);
                setCreateModalOpen(false);
                await loadOwners(filters);
            } else {
                throw new Error(response.message || 'Failed to create owner');
            }
        } catch (error: any) {
            setError(error.message || 'Failed to create owner');
        } finally {
            setModalLoading(false);
        }
    };

    const handleEditSubmit = async (ownerData: Omit<Owner, 'id'>) => {
        if (!editingOwner) return;
        
        setModalLoading(true);
        try {
            const response = await updateOwner(editingOwner.id, ownerData);
            if (response.success) {
                setSnackbarMessage('Owner updated successfully');
                setSnackbarOpen(true);
                setEditModalOpen(false);
                setEditingOwner(null);
                await loadOwners(filters);
            } else {
                throw new Error(response.message || 'Failed to update owner');
            }
        } catch (error: any) {
            setError(error.message || 'Failed to update owner');
        } finally {
            setModalLoading(false);
        }
    };

    const handleCreateCancel = () => {
        setCreateModalOpen(false);
    };

    const handleEditCancel = () => {
        setEditModalOpen(false);
        setEditingOwner(null);
    };

    const handleDeleteClick = (owner: Owner) => {
        setOwnerToDelete(owner);
        setDeleteDialogOpen(true);
    };

    const handleDeleteConfirm = async () => {
        if (!ownerToDelete) return;

        setLoading(true);
        try {
            const response = await deleteOwner(ownerToDelete.id);
            if (response.success) {
                setSnackbarMessage('Owner deleted successfully');
                setSnackbarOpen(true);
                
                const remainingItems = paginatedData.totalCount - 1;
                const currentPage = paginatedData.page;
                const itemsPerPage = paginatedData.limit;
                const newTotalPages = Math.ceil(remainingItems / itemsPerPage);
                
                if (currentPage > newTotalPages && newTotalPages > 0) {
                    updateFilter('page', newTotalPages);
                } else {
                    await loadOwners(filters);
                }
            } else {
                setError(response.message || 'Failed to delete owner');
            }
        } catch (err: any) {
            setError(err.message || 'Failed to delete owner');
        } finally {
            setLoading(false);
            setDeleteDialogOpen(false);
            setOwnerToDelete(null);
        }
    };

    const handleDeleteCancel = () => {
        setDeleteDialogOpen(false);
        setOwnerToDelete(null);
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
            loadOwners(initialFilters);
        } else {
            const isPaginationChange = 
                filters.page !== 1 || 
                filters.limit !== initialFilters.limit || 
                filters.sortBy !== initialFilters.sortBy || 
                filters.sortOrder !== initialFilters.sortOrder;

            if (isPaginationChange) {
                loadOwners(filters);
            } else {
                searchTimeoutRef.current = setTimeout(() => {
                    loadOwners(filters);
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

        filters.birthDateFrom,
        filters.birthDateTo,

        isInitialized, 
        loadOwners
    ]);

    const handleSnackbarClose = () => {
        setSnackbarOpen(false);
        setSnackbarMessage('');
    };

    const { data: owners, totalCount, page, limit, totalPages } = paginatedData;

    return (
        <Container maxWidth="lg">
            <Box sx={{ py: 3 }}>
                <Box sx={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', mb: 3 }}>
                    <Typography variant="h4" component="h1">
                        Owners ({totalCount})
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
                            Add Owner
                        </Button>
                    </Box>
                </Box>

                <OwnerFilters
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
                ) : owners && owners.length > 0 ? (
                    <>
                        <Box sx={{ display: 'flex', flexWrap: 'wrap', mx: -1.5, mb: 3 }}>
                            {owners.map((owner) => (
                                <Box sx={{ width: { xs: '100%', sm: '50%', md: '33.33%' }, p: 1.5 }} key={owner.id}>
                                    <Card>
                                        <CardContent sx={{ 
                                            display: 'flex', 
                                            flexDirection: 'column', 
                                            alignItems: 'center',
                                            textAlign: 'center',
                                            flexGrow: 1
                                        }}>
                                            <Avatar 
                                                src={owner.photo} 
                                                sx={{ 
                                                    width: 80, 
                                                    height: 80, 
                                                    mb: 2,
                                                    fontSize: '2rem'
                                                }}
                                            >
                                                {owner.name.charAt(0)}
                                            </Avatar>
                                            <Typography variant="h6" component="h2">
                                                {owner.name}
                                            </Typography>
                                            <Typography color="text.secondary" gutterBottom>
                                                {owner.address}
                                            </Typography>
                                            {owner.birthDate && (
                                                <Typography variant="body2">
                                                    Birth Date: {new Date(owner.birthDate).toLocaleDateString()}
                                                </Typography>
                                            )}
                                        </CardContent>
                                        <CardActions>
                                            <IconButton
                                                size="small"
                                                color="primary"
                                                onClick={() => handleEditClick(owner)}
                                            >
                                                <EditIcon />
                                            </IconButton>
                                            <IconButton
                                                size="small"
                                                color="error"
                                                onClick={() => handleDeleteClick(owner)}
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
                            No owners found
                        </Typography>
                        <Button
                            variant="contained"
                            startIcon={<AddIcon />}
                            sx={{ mt: 2 }}
                            onClick={handleCreateClick}
                        >
                            Add First Owner
                        </Button>
                    </Box>
                )}
            </Box>

            {/* Create Owner Dialog */}
            <OwnerDialog
                open={createModalOpen}
                onClose={handleCreateCancel}
                onSubmit={handleCreateSubmit}
                isLoading={modalLoading}
                title="Create New Owner"
            />

            {/* Edit Owner Dialog */}
            <OwnerDialog
                open={editModalOpen}
                onClose={handleEditCancel}
                onSubmit={handleEditSubmit}
                owner={editingOwner}
                isLoading={modalLoading}
                title="Edit Owner"
            />

            {/* Delete Confirmation Dialog */}
            <Dialog open={deleteDialogOpen} onClose={handleDeleteCancel}>
                <DialogTitle>Confirm Delete</DialogTitle>
                <DialogContent>
                    Are you sure you want to delete "{ownerToDelete?.name}"? This action cannot be undone.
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

export default Owners;