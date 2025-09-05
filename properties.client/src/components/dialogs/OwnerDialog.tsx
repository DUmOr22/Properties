import React, { useState, useCallback, useEffect } from 'react';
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
    Alert
} from '@mui/material';
import {
    PhotoCamera,
    Delete as DeleteIcon,
    Save as SaveIcon,
    Cancel as CancelIcon,
    Close as CloseIcon
} from '@mui/icons-material';
import type { Owner } from '../../types';

interface OwnerDialogProps {
    open: boolean;
    onClose: () => void;
    onSubmit: (ownerData: Omit<Owner, 'id'>) => Promise<void>;
    owner?: Owner | null;
    isLoading?: boolean;
    title: string;
}

const OwnerDialog: React.FC<OwnerDialogProps> = ({
    open,
    onClose,
    onSubmit,
    owner,
    isLoading = false,
    title
}) => {
    const [formData, setFormData] = useState({
        name: '',
        address: '',
        photo: '',
        birthDate: ''
    });
    const [photoFile, setPhotoFile] = useState<File | null>(null);
    const [photoPreview, setPhotoPreview] = useState<string>('');
    const [errors, setErrors] = useState<Record<string, string>>({});
    const [photoError, setPhotoError] = useState<string>('');
    const [submitError, setSubmitError] = useState<string>('');

    // Reset form when modal opens/closes or owner changes
    useEffect(() => {
        if (open) {
            if (owner) {
                setFormData({
                    name: owner.name || '',
                    address: owner.address || '',
                    photo: owner.photo || '',
                    birthDate: owner.birthDate ? new Date(owner.birthDate).toISOString().split('T')[0] : ''
                });
                setPhotoPreview(owner.photo || '');
            } else {
                setFormData({
                    name: '',
                    address: '',
                    photo: '',
                    birthDate: ''
                });
                setPhotoPreview('');
            }
            setPhotoFile(null);
            setErrors({});
            setPhotoError('');
            setSubmitError('');
        }
    }, [open, owner]);

    const validateForm = () => {
        const newErrors: Record<string, string> = {};

        if (!formData.name.trim()) {
            newErrors.name = 'Name is required';
        }

        if (!formData.address.trim()) {
            newErrors.address = 'Address is required';
        }

        if (!formData.birthDate) {
            newErrors.birthDate = 'Birth date is required';
        }

        setErrors(newErrors);
        return Object.keys(newErrors).length === 0;
    };

    const handleInputChange = (field: string, value: string) => {
        setFormData(prev => ({ ...prev, [field]: value }));
        if (errors[field]) {
            setErrors(prev => ({ ...prev, [field]: '' }));
        }
        if (submitError) {
            setSubmitError('');
        }
    };

    const handleFileChange = useCallback((event: React.ChangeEvent<HTMLInputElement>) => {
        const file = event.target.files?.[0];
        setPhotoError('');

        if (!file) return;

        if (!file.type.match(/^image\/(png|jpg|jpeg)$/)) {
            setPhotoError('Only PNG and JPG files are allowed');
            return;
        }

        if (file.size > 5 * 1024 * 1024) {
            setPhotoError('File size must be less than 5MB');
            return;
        }

        setPhotoFile(file);

        const reader = new FileReader();
        reader.onload = (e) => {
            setPhotoPreview(e.target?.result as string);
        };
        reader.readAsDataURL(file);
    }, []);

    const handleRemovePhoto = () => {
        setPhotoFile(null);
        setPhotoPreview('');
        setFormData(prev => ({ ...prev, photo: '' }));
        setPhotoError('');
    };

    const convertFileToBase64 = (file: File): Promise<string> => {
        return new Promise((resolve, reject) => {
            const reader = new FileReader();
            reader.onload = () => resolve(reader.result as string);
            reader.onerror = reject;
            reader.readAsDataURL(file);
        });
    };

    const handleSubmit = async () => {
        if (!validateForm()) return;

        setSubmitError('');

        try {
            let photoData = formData.photo;

            // Convert file to base64 if new file selected
            if (photoFile) {
                photoData = await convertFileToBase64(photoFile);
            }

            const ownerData = {
                name: formData.name.trim(),
                address: formData.address.trim(),
                photo: photoData,
                birthDate: new Date(formData.birthDate)
            };

            await onSubmit(ownerData);
        } catch (error: any) {
            setSubmitError(error.message || 'An error occurred while saving');
        }
    };

    const handleClose = () => {
        if (!isLoading) {
            onClose();
        }
    };

    return (
        <Dialog 
            open={open} 
            onClose={handleClose} 
            maxWidth="md" 
            fullWidth
            PaperProps={{
                sx: { minHeight: '600px' }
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

                <Box sx={{ display: 'flex', flexWrap: 'wrap', mx: -1.5, mb: 3 }}>
                    {/* Photo Upload Section */}
                    <Box sx={{ width: { xs: '100%', md: '33.33%' }, p: 1.5 }}>
                        <Box sx={{ display: 'flex', flexDirection: 'column', alignItems: 'center' }}>
                            <Avatar
                                src={photoPreview}
                                sx={{ width: 120, height: 120, mb: 2 }}
                            >
                                {!photoPreview && formData.name.charAt(0).toUpperCase()}
                            </Avatar>

                            <input
                                accept="image/png,image/jpg,image/jpeg"
                                style={{ display: 'none' }}
                                id="photo-upload"
                                type="file"
                                onChange={handleFileChange}
                            />
                            <label htmlFor="photo-upload">
                                <Button
                                    variant="outlined"
                                    component="span"
                                    startIcon={<PhotoCamera />}
                                    size="small"
                                    disabled={isLoading}
                                >
                                    Upload Photo
                                </Button>
                            </label>

                            {photoPreview && (
                                <IconButton
                                    onClick={handleRemovePhoto}
                                    size="small"
                                    color="error"
                                    sx={{ mt: 1 }}
                                    disabled={isLoading}
                                >
                                    <DeleteIcon />
                                </IconButton>
                            )}

                            {photoError && (
                                <FormHelperText error sx={{ mt: 1, textAlign: 'center' }}>
                                    {photoError}
                                </FormHelperText>
                            )}

                            <Typography variant="caption" color="text.secondary" sx={{ mt: 1, textAlign: 'center' }}>
                                PNG or JPG, max 5MB
                            </Typography>
                        </Box>
                    </Box>

                    {/* Form Fields */}
                    <Box sx={{ width: { xs: '100%', md: '66.67%' }, p: 1.5 }}>
                        <Box sx={{ display: 'flex', flexWrap: 'wrap', mx: -1.5, mb: 3 }}>
                            <Box sx={{ width: { xs: '100%' }, p: 1.5 }}>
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
                            </Box>

                            <Box sx={{ width: { xs: '100%' }, p: 1.5 }}>
                                <TextField
                                    fullWidth
                                    label="Address"
                                    value={formData.address}
                                    onChange={(e) => handleInputChange('address', e.target.value)}
                                    error={!!errors.address}
                                    helperText={errors.address}
                                    required
                                    multiline
                                    rows={3}
                                    disabled={isLoading}
                                />
                            </Box>

                            <Box sx={{ width: { xs: '100%' }, p: 1.5 }}>
                                <TextField
                                    fullWidth
                                    label="Birth Date"
                                    type="date"
                                    value={formData.birthDate}
                                    onChange={(e) => handleInputChange('birthDate', e.target.value)}
                                    error={!!errors.birthDate}
                                    helperText={errors.birthDate}
                                    required
                                    InputLabelProps={{ shrink: true }}
                                    disabled={isLoading}
                                />
                            </Box>
                        </Box>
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
                    disabled={isLoading || !!photoError}
                >
                    {isLoading ? 'Saving...' : 'Save Owner'}
                </Button>
            </DialogActions>
        </Dialog>
    );
};

export default OwnerDialog;