import React, { useState, useCallback, useEffect, useRef } from 'react';
import {
    Dialog,
    DialogTitle,
    DialogContent,
    DialogActions,
    Box,
    TextField,
    Button,
    Avatar,
    IconButton,
    FormHelperText,
    Typography,
    Alert,
    Autocomplete,
    ImageList,
    ImageListItem,
    ImageListItemBar
} from '@mui/material';
import {
    PhotoCamera,
    Delete as DeleteIcon,
    Save as SaveIcon,
    Cancel as CancelIcon,
    Close as CloseIcon
} from '@mui/icons-material';
import { fetchOwners } from '../../services/owners';
import type { Property, Owner, PropertyImage } from '../../types';

interface PropertyDialogProps {
    open: boolean;
    onClose: () => void;
    onSubmit: (
        propertyData: Omit<Property, 'id'>, 
        newImages: File[], 
        deletedImageIds: string[]
    ) => Promise<void>;
    property?: Property | null;
    isLoading?: boolean;
    title: string;
}

// Cache global para owners
const ownersCache = {
    data: null as Owner[] | null,
    timestamp: null as number | null,
    isLoading: false,
    CACHE_DURATION: 5 * 60 * 1000
};

const PropertyDialog: React.FC<PropertyDialogProps> = ({
    open,
    onClose,
    onSubmit,
    property,
    isLoading = false,
    title
}) => {
    const [formData, setFormData] = useState({
        name: '',
        address: '',
        price: 0,
        codeInternal: '',
        year: new Date().getFullYear(),
        ownerId: ''
    });
    const [owners, setOwners] = useState<Owner[]>([]);
    const [selectedOwner, setSelectedOwner] = useState<Owner | null>(null);
    
    const [existingImages, setExistingImages] = useState<PropertyImage[]>([]);
    const [newImageFiles, setNewImageFiles] = useState<File[]>([]);
    const [newImagePreviews, setNewImagePreviews] = useState<string[]>([]);
    const [deletedImageIds, setDeletedImageIds] = useState<string[]>([]);
    
    const [errors, setErrors] = useState<Record<string, string>>({});
    const [imageError, setImageError] = useState<string>('');
    const [submitError, setSubmitError] = useState<string>('');
    const [ownersLoading, setOwnersLoading] = useState(false);

    const abortControllerRef = useRef<AbortController | null>(null);
    const isMountedRef = useRef(true);

    const isCacheValid = useCallback(() => {
        if (!ownersCache.data || !ownersCache.timestamp) {
            return false;
        }
        return (Date.now() - ownersCache.timestamp) < ownersCache.CACHE_DURATION;
    }, []);

    const loadOwners = useCallback(async (forceReload = false) => {
        if (ownersCache.isLoading && !forceReload) {
            while (ownersCache.isLoading) {
                await new Promise(resolve => setTimeout(resolve, 100));
            }
            if (ownersCache.data && isMountedRef.current) {
                setOwners(ownersCache.data);
            }
            return;
        }

        if (!forceReload && isCacheValid()) {
            if (isMountedRef.current) {
                setOwners(ownersCache.data!);
            }
            return;
        }

        if (abortControllerRef.current) {
            abortControllerRef.current.abort();
        }

        abortControllerRef.current = new AbortController();
        ownersCache.isLoading = true;
        setOwnersLoading(true);

        try {
            const response = await fetchOwners({ page: 1, limit: 1000 });
            
            if (abortControllerRef.current?.signal.aborted) {
                return;
            }

            if (response.success && isMountedRef.current) {
                const ownersData = Array.isArray(response.data) 
                    ? response.data 
                    : response.data?.data || [];
                
                ownersCache.data = ownersData;
                ownersCache.timestamp = Date.now();
                
                setOwners(ownersData);
            }
        } catch (error: any) {
            if (error.name !== 'AbortError' && isMountedRef.current) {
                console.error('Error loading owners:', error);
                if (ownersCache.data) {
                    setOwners(ownersCache.data);
                }
            }
        } finally {
            ownersCache.isLoading = false;
            if (isMountedRef.current) {
                setOwnersLoading(false);
            }
        }
    }, [isCacheValid]);

    useEffect(() => {
        if (open) {
            loadOwners();
        }
    }, [open, loadOwners]);

    useEffect(() => {
        if (open) {
            if (property) {
                setFormData({
                    name: property.name || '',
                    address: property.address || '',
                    price: property.price || 0,
                    codeInternal: property.codeInternal || '',
                    year: property.year || new Date().getFullYear(),
                    ownerId: property.ownerId || ''
                });
                
                if (owners.length > 0 && property.ownerId) {
                    const owner = owners.find(o => o.id === property.ownerId);
                    setSelectedOwner(owner || null);
                }
                
                setExistingImages(property.images || []);
            } else {
                setFormData({
                    name: '',
                    address: '',
                    price: 0,
                    codeInternal: '',
                    year: new Date().getFullYear(),
                    ownerId: ''
                });
                setSelectedOwner(null);
                setExistingImages([]);
            }
            
            setNewImageFiles([]);
            setNewImagePreviews([]);
            setDeletedImageIds([]);
            setErrors({});
            setImageError('');
            setSubmitError('');
        }
    }, [open, property, owners]);

    useEffect(() => {
        isMountedRef.current = true;
        
        return () => {
            isMountedRef.current = false;
            if (abortControllerRef.current) {
                abortControllerRef.current.abort();
            }
        };
    }, []);

    const validateForm = () => {
        const newErrors: Record<string, string> = {};

        if (!formData.name.trim()) {
            newErrors.name = 'Name is required';
        }

        if (!formData.address.trim()) {
            newErrors.address = 'Address is required';
        }

        if (!formData.codeInternal.trim()) {
            newErrors.codeInternal = 'Code Internal is required';
        }

        if (formData.price <= 0) {
            newErrors.price = 'Price must be greater than 0';
        }

        if (formData.year < 1900 || formData.year > new Date().getFullYear() + 10) {
            newErrors.year = 'Invalid year';
        }

        if (!formData.ownerId) {
            newErrors.ownerId = 'Owner is required';
        }

        setErrors(newErrors);
        return Object.keys(newErrors).length === 0;
    };

    const handleInputChange = (field: string, value: any) => {
        setFormData(prev => ({ ...prev, [field]: value }));
        if (errors[field]) {
            setErrors(prev => ({ ...prev, [field]: '' }));
        }
        if (submitError) {
            setSubmitError('');
        }
    };

    const handleOwnerChange = (owner: Owner | null) => {
        setSelectedOwner(owner);
        handleInputChange('ownerId', owner?.id || '');
    };

    const handleNewImageChange = useCallback((event: React.ChangeEvent<HTMLInputElement>) => {
        const files = Array.from(event.target.files || []);
        setImageError('');

        const validFiles = files.filter(file => {
            if (!file.type.match(/^image\/(png|jpg|jpeg)$/)) {
                setImageError('Only PNG and JPG files are allowed');
                return false;
            }
            if (file.size > 5 * 1024 * 1024) {
                setImageError('File size must be less than 5MB');
                return false;
            }
            return true;
        });

        if (validFiles.length !== files.length) return;

        setNewImageFiles(prev => [...prev, ...validFiles]);

        validFiles.forEach(file => {
            const reader = new FileReader();
            reader.onload = (e) => {
                if (isMountedRef.current) {
                    setNewImagePreviews(prev => [...prev, e.target?.result as string]);
                }
            };
            reader.readAsDataURL(file);
        });

        event.target.value = '';
    }, []);

    const handleRemoveExistingImage = (imageId: string) => {
        setExistingImages(prev => prev.filter(img => img.id !== imageId));
        setDeletedImageIds(prev => [...prev, imageId]);
        setImageError('');
    };

    const handleRemoveNewImage = (index: number) => {
        setNewImageFiles(prev => prev.filter((_, i) => i !== index));
        setNewImagePreviews(prev => prev.filter((_, i) => i !== index));
        setImageError('');
    };

    const handleSubmit = async () => {
        if (!validateForm()) return;

        setSubmitError('');

        try {
            const propertyData = {
                name: formData.name.trim(),
                address: formData.address.trim(),
                price: formData.price,
                codeInternal: formData.codeInternal.trim(),
                year: formData.year,
                ownerId: formData.ownerId
            };

            await onSubmit(propertyData, newImageFiles, deletedImageIds);
        } catch (error: any) {
            if (isMountedRef.current) {
                setSubmitError(error.message || 'An error occurred while saving');
            }
        }
    };

    const handleClose = () => {
        if (!isLoading) {
            onClose();
        }
    };

    const handleRefreshOwners = () => {
        loadOwners(true);
    };

    const allImages = [
        ...existingImages.map(img => ({ ...img, isExisting: true })),
        ...newImagePreviews.map((preview, index) => ({ 
            id: `new-${index}`, 
            file: preview, 
            isExisting: false, 
            index 
        }))
    ];

    return (
        <Dialog 
            open={open} 
            onClose={handleClose} 
            maxWidth="lg" 
            fullWidth
            PaperProps={{
                sx: { minHeight: '700px' }
            }}
        >
            <DialogTitle sx={{ 
                display: 'flex', 
                justifyContent: 'space-between', 
                alignItems: 'center',
                fontSize: '1.25rem',
                fontWeight: 500
            }}>
                {title}
                <IconButton onClick={handleClose} disabled={isLoading}>
                    <CloseIcon />
                </IconButton>
            </DialogTitle>

            <DialogContent dividers>
                {submitError && (
                    <Alert severity="error" sx={{ mb: 2 }}>
                        {submitError}
                    </Alert>
                )}

                <Box sx={{ display: 'flex', flexWrap: 'wrap', mx: -1.5 }}>
                    {/* Property Info */}
                    <Box sx={{ width: { xs: '100%', md: '50%' }, p: 1.5 }}>
                        <Typography variant="h6" sx={{ mb: 2 }}>Property Information</Typography>
                        
                        <Box sx={{ display: 'flex', flexDirection: 'column', gap: 2 }}>
                            <TextField
                                fullWidth
                                label="Name"
                                value={formData.name}
                                onChange={(e) => handleInputChange('name', e.target.value)}
                                error={!!errors.name}
                                helperText={errors.name}
                                required
                                disabled={isLoading}
                            />

                            <TextField
                                fullWidth
                                label="Address"
                                value={formData.address}
                                onChange={(e) => handleInputChange('address', e.target.value)}
                                error={!!errors.address}
                                helperText={errors.address}
                                required
                                multiline
                                rows={2}
                                disabled={isLoading}
                            />

                            <TextField
                                fullWidth
                                label="Code Internal"
                                value={formData.codeInternal}
                                onChange={(e) => handleInputChange('codeInternal', e.target.value)}
                                error={!!errors.codeInternal}
                                helperText={errors.codeInternal}
                                required
                                disabled={isLoading}
                            />

                            <TextField
                                fullWidth
                                label="Price"
                                type="number"
                                value={formData.price}
                                onChange={(e) => handleInputChange('price', Number(e.target.value))}
                                error={!!errors.price}
                                helperText={errors.price}
                                required
                                disabled={isLoading}
                            />

                            <TextField
                                fullWidth
                                label="Year"
                                type="number"
                                value={formData.year}
                                onChange={(e) => handleInputChange('year', Number(e.target.value))}
                                error={!!errors.year}
                                helperText={errors.year}
                                required
                                disabled={isLoading}
                            />

                            <Box>
                                <Autocomplete
                                    options={owners}
                                    getOptionLabel={(owner) => owner.name}
                                    value={selectedOwner}
                                    onChange={(_, newValue) => handleOwnerChange(newValue)}
                                    loading={ownersLoading}
                                    disabled={isLoading}
                                    renderInput={(params) => (
                                        <TextField 
                                            {...params} 
                                            label="Owner" 
                                            required
                                            error={!!errors.ownerId}
                                            helperText={errors.ownerId || (ownersLoading ? 'Loading owners...' : '')}
                                        />
                                    )}
                                    renderOption={(props, owner) => {
                                        const { key, ...otherProps } = props;
                                        return (
                                            <Box 
                                                key={key}
                                                component="li" 
                                                {...otherProps} 
                                                sx={{ display: 'flex', alignItems: 'center', gap: 1 }}
                                            >
                                                <Avatar 
                                                    src={owner.photo} 
                                                    sx={{ width: 24, height: 24 }}
                                                >
                                                    {owner.name.charAt(0)}
                                                </Avatar>
                                                {owner.name}
                                            </Box>
                                        );
                                    }}
                                />
                                
                                {owners.length === 0 && !ownersLoading && (
                                    <Box sx={{ mt: 1 }}>
                                        <Button 
                                            size="small" 
                                            onClick={handleRefreshOwners}
                                            disabled={isLoading}
                                        >
                                            Retry loading owners
                                        </Button>
                                    </Box>
                                )}
                            </Box>
                        </Box>
                    </Box>

                    {/* Images Section */}
                    <Box sx={{ width: { xs: '100%', md: '50%' }, p: 1.5 }}>
                        <Typography variant="h6" sx={{ mb: 2 }}>Property Images</Typography>
                        
                        <Box sx={{ mb: 2 }}>
                            <input
                                accept="image/png,image/jpg,image/jpeg"
                                style={{ display: 'none' }}
                                id="images-upload"
                                type="file"
                                multiple
                                onChange={handleNewImageChange}
                            />
                            <label htmlFor="images-upload">
                                <Button
                                    variant="outlined"
                                    component="span"
                                    startIcon={<PhotoCamera />}
                                    disabled={isLoading}
                                    fullWidth
                                >
                                    Add Images
                                </Button>
                            </label>

                            {imageError && (
                                <FormHelperText error sx={{ mt: 1 }}>
                                    {imageError}
                                </FormHelperText>
                            )}

                            <Typography variant="caption" color="text.secondary" sx={{ display: 'block', mt: 1 }}>
                                PNG or JPG, max 5MB each
                            </Typography>
                        </Box>

                        {allImages.length > 0 && (
                            <ImageList cols={2} rowHeight={120}>
                                {allImages.map((image, index) => (
                                    <ImageListItem key={image.id}>
                                        <img
                                            src={image.file}
                                            alt={`Preview ${index + 1}`}
                                            style={{ height: 120, objectFit: 'cover' }}
                                        />
                                        <ImageListItemBar
                                            actionIcon={
                                                <IconButton
                                                    sx={{ color: 'rgba(255, 255, 255, 0.54)' }}
                                                    onClick={() => {
                                                        if (image.isExisting) {
                                                            handleRemoveExistingImage(image.id);
                                                        } else if ('index' in image) {
                                                            handleRemoveNewImage(image.index);
                                                        }
                                                    }}
                                                    disabled={isLoading}
                                                >
                                                    <DeleteIcon />
                                                </IconButton>
                                            }
                                            title={image.isExisting ? 'Delete existing image' : 'Remove new image'}
                                        />
                                    </ImageListItem>
                                ))}
                            </ImageList>
                        )}

                        {(deletedImageIds.length > 0 || newImageFiles.length > 0) && (
                            <Box sx={{ mt: 2, p: 2, bgcolor: 'grey.50', borderRadius: 1 }}>
                                {deletedImageIds.length > 0 && (
                                    <Typography variant="body2" color="error">
                                        {deletedImageIds.length} image(s) will be deleted
                                    </Typography>
                                )}
                                {newImageFiles.length > 0 && (
                                    <Typography variant="body2" color="success.main">
                                        {newImageFiles.length} new image(s) will be added
                                    </Typography>
                                )}
                            </Box>
                        )}
                    </Box>
                </Box>
            </DialogContent>

            <DialogActions sx={{ p: 2 }}>
                <Button
                    variant="outlined"
                    onClick={handleClose}
                    startIcon={<CancelIcon />}
                    disabled={isLoading}
                >
                    Cancel
                </Button>
                <Button
                    variant="contained"
                    onClick={handleSubmit}
                    startIcon={<SaveIcon />}
                    disabled={isLoading || !!imageError || ownersLoading}
                >
                    {isLoading ? 'Saving...' : 'Save Property'}
                </Button>
            </DialogActions>
        </Dialog>
    );
};

export default PropertyDialog;