import React, { useState, useEffect } from 'react';
import {
    Dialog,
    DialogTitle,
    DialogContent,
    DialogActions,
    Box,
    TextField,
    Button,
    Typography,
    Alert,
    Table,
    TableBody,
    TableCell,
    TableContainer,
    TableHead,
    TableRow,
    Paper,
    IconButton,
    Fab
} from '@mui/material';
import {
    Close as CloseIcon,
    Add as AddIcon,
    Delete as DeleteIcon,
    Save as SaveIcon,
    Cancel as CancelIcon
} from '@mui/icons-material';
import { 
    fetchPropertyTraces, 
    addPropertyTrace, 
    deletePropertyTrace 
} from '../../services/propertyTraces';
import type { Property, PropertyTrace } from '../../types';

interface PropertyTracesDialogProps {
    open: boolean;
    onClose: () => void;
    property: Property | null;
}

const PropertyTracesDialog: React.FC<PropertyTracesDialogProps> = ({
    open,
    onClose,
    property
}) => {
    const [traces, setTraces] = useState<PropertyTrace[]>([]);
    const [loading, setLoading] = useState(false);
    const [error, setError] = useState<string>('');
    const [showAddForm, setShowAddForm] = useState(false);
    const [newTrace, setNewTrace] = useState({
        dateSale: '',
        name: '',
        value: 0,
        tax: 0
    });
    const [formErrors, setFormErrors] = useState<Record<string, string>>({});

    // Load traces when dialog opens
    useEffect(() => {
        if (open && property) {
            loadTraces();
        }
    }, [open, property]);

    const loadTraces = async () => {
        if (!property) return;
        
        setLoading(true);
        setError('');
        
        try {
            const response = await fetchPropertyTraces(property.id);
            if (response.success) {
                setTraces(response.data);
            } else {
                setError(response.message || 'Failed to load property traces');
            }
        } catch (err: any) {
            setError(err.message || 'An error occurred loading traces');
        } finally {
            setLoading(false);
        }
    };

    const resetNewTrace = () => {
        setNewTrace({
            dateSale: '',
            name: '',
            value: 0,
            tax: 0
        });
        setFormErrors({});
    };

    const handleAddClick = () => {
        setShowAddForm(true);
        resetNewTrace();
    };

    const handleCancelAdd = () => {
        setShowAddForm(false);
        resetNewTrace();
    };

    const validateTrace = () => {
        const errors: Record<string, string> = {};

        if (!newTrace.dateSale) {
            errors.dateSale = 'Date is required';
        }

        if (!newTrace.name.trim()) {
            errors.name = 'Name is required';
        }

        if (newTrace.value <= 0) {
            errors.value = 'Value must be greater than 0';
        }

        if (newTrace.tax < 0) {
            errors.tax = 'Tax cannot be negative';
        }

        setFormErrors(errors);
        return Object.keys(errors).length === 0;
    };

    const handleSaveTrace = async () => {
        if (!property || !validateTrace()) return;

        setLoading(true);
        try {
            const traceData = {
                dateSale: new Date(newTrace.dateSale),
                name: newTrace.name.trim(),
                value: newTrace.value,
                tax: newTrace.tax,
                idProperty: property.id
            };

            const response = await addPropertyTrace(traceData);
            if (response.success) {
                await loadTraces(); // Reload traces
                setShowAddForm(false);
                resetNewTrace();
            } else {
                setError(response.message || 'Failed to add trace');
            }
        } catch (err: any) {
            setError(err.message || 'An error occurred adding trace');
        } finally {
            setLoading(false);
        }
    };

    const handleDeleteTrace = async (traceId: string) => {
        if (!confirm('Are you sure you want to delete this trace?')) return;

        setLoading(true);
        try {
            const response = await deletePropertyTrace(traceId);
            if (response.success) {
                await loadTraces(); // Reload traces
            } else {
                setError(response.message || 'Failed to delete trace');
            }
        } catch (err: any) {
            setError(err.message || 'An error occurred deleting trace');
        } finally {
            setLoading(false);
        }
    };

    const formatCurrency = (amount: number) => {
        return new Intl.NumberFormat('en-US', {
            style: 'currency',
            currency: 'USD'
        }).format(amount);
    };

    const formatDate = (date: Date | string) => {
        return new Date(date).toLocaleDateString();
    };

    return (
        <Dialog 
            open={open} 
            onClose={onClose} 
            maxWidth="lg" 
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
                Property History - {property?.name}
                <IconButton onClick={onClose}>
                    <CloseIcon />
                </IconButton>
            </DialogTitle>

            <DialogContent dividers>
                {error && (
                    <Alert severity="error" sx={{ mb: 2 }} onClose={() => setError('')}>
                        {error}
                    </Alert>
                )}

                {/* Property Summary */}
                <Box sx={{ mb: 3, p: 2, bgcolor: 'grey.50', borderRadius: 1 }}>
                    <Typography variant="h6" gutterBottom>
                        {property?.name}
                    </Typography>
                    <Typography variant="body2" color="text.secondary">
                        {property?.address}
                    </Typography>
                    <Typography variant="body2" color="text.secondary">
                        Code: {property?.codeInternal} | Current Price: {property ? formatCurrency(property.price) : ''}
                    </Typography>
                </Box>

                {/* Add New Trace Form */}
                {showAddForm && (
                    <Box sx={{ mb: 3, p: 2, border: '1px solid', borderColor: 'divider', borderRadius: 1 }}>
                        <Typography variant="h6" sx={{ mb: 2 }}>Add New Trace</Typography>
                        
                        <Box sx={{ display: 'flex', flexWrap: 'wrap', mx: -1.5, mb: 3 }}>
                            <Box sx={{ width: { xs: '100%', md: '50%' }, p: 1.5 }}>
                                <TextField
                                    fullWidth
                                    label="Date"
                                    type="date"
                                    value={newTrace.dateSale}
                                    onChange={(e) => setNewTrace(prev => ({ ...prev, dateSale: e.target.value }))}
                                    error={!!formErrors.dateSale}
                                    helperText={formErrors.dateSale}
                                    InputLabelProps={{ shrink: true }}
                                    disabled={loading}
                                />
                            </Box>

                            <Box sx={{ width: { xs: '100%', md: '50%' }, p: 1.5 }}>
                                <TextField
                                    fullWidth
                                    label="Name/Description"
                                    value={newTrace.name}
                                    onChange={(e) => setNewTrace(prev => ({ ...prev, name: e.target.value }))}
                                    error={!!formErrors.name}
                                    helperText={formErrors.name}
                                    disabled={loading}
                                />
                            </Box>

                            <Box sx={{ width: { xs: '100%', md: '50%' }, p: 1.5 }}>
                                <TextField
                                    fullWidth
                                    label="Value"
                                    type="number"
                                    value={newTrace.value}
                                    onChange={(e) => setNewTrace(prev => ({ ...prev, value: Number(e.target.value) }))}
                                    error={!!formErrors.value}
                                    helperText={formErrors.value}
                                    disabled={loading}
                                />
                            </Box>

                            <Box sx={{ width: { xs: '100%', md: '50%' }, p: 1.5 }}>
                                <TextField
                                    fullWidth
                                    label="Tax"
                                    type="number"
                                    value={newTrace.tax}
                                    onChange={(e) => setNewTrace(prev => ({ ...prev, tax: Number(e.target.value) }))}
                                    error={!!formErrors.tax}
                                    helperText={formErrors.tax}
                                    disabled={loading}
                                />
                            </Box>

                            <Box sx={{ width: { xs: '100%' }, p: 1.5 }}>
                                <Box sx={{ display: 'flex', gap: 1 }}>
                                    <Button
                                        variant="contained"
                                        onClick={handleSaveTrace}
                                        startIcon={<SaveIcon />}
                                        disabled={loading}
                                    >
                                        Save Trace
                                    </Button>
                                    <Button
                                        variant="outlined"
                                        onClick={handleCancelAdd}
                                        startIcon={<CancelIcon />}
                                        disabled={loading}
                                    >
                                        Cancel
                                    </Button>
                                </Box>
                            </Box>
                        </Box>
                    </Box>
                )}

                {/* Traces Table */}
                <Box sx={{ position: 'relative' }}>
                    {!showAddForm && (
                        <Fab
                            color="primary"
                            size="small"
                            onClick={handleAddClick}
                            sx={{ position: 'absolute', top: -28, right: 0, zIndex: 1 }}
                            disabled={loading}
                        >
                            <AddIcon />
                        </Fab>
                    )}

                    <TableContainer component={Paper} variant="outlined">
                        <Table>
                            <TableHead>
                                <TableRow>
                                    <TableCell>Date</TableCell>
                                    <TableCell>Name/Description</TableCell>
                                    <TableCell align="right">Value</TableCell>
                                    <TableCell align="right">Tax</TableCell>
                                    <TableCell align="right">Total</TableCell>
                                    <TableCell align="center">Actions</TableCell>
                                </TableRow>
                            </TableHead>
                            <TableBody>
                                {traces.length === 0 ? (
                                    <TableRow>
                                        <TableCell colSpan={6} align="center" sx={{ py: 4 }}>
                                            <Typography color="text.secondary">
                                                No traces found for this property
                                            </Typography>
                                        </TableCell>
                                    </TableRow>
                                ) : (
                                    traces.map((trace) => (
                                        <TableRow key={trace.id} hover>
                                            <TableCell>
                                                {formatDate(trace.dateSale)}
                                            </TableCell>
                                            <TableCell>
                                                {trace.name}
                                            </TableCell>
                                            <TableCell align="right">
                                                {formatCurrency(trace.value)}
                                            </TableCell>
                                            <TableCell align="right">
                                                {formatCurrency(trace.tax)}
                                            </TableCell>
                                            <TableCell align="right">
                                                <Typography variant="body2" fontWeight="bold">
                                                    {formatCurrency(trace.value + trace.tax)}
                                                </Typography>
                                            </TableCell>
                                            <TableCell align="center">
                                                <IconButton
                                                    size="small"
                                                    color="error"
                                                    onClick={() => handleDeleteTrace(trace.id)}
                                                    disabled={loading}
                                                >
                                                    <DeleteIcon />
                                                </IconButton>
                                            </TableCell>
                                        </TableRow>
                                    ))
                                )}
                            </TableBody>
                        </Table>
                    </TableContainer>

                    {traces.length > 0 && (
                        <Box sx={{ mt: 2, p: 2, bgcolor: 'grey.50', borderRadius: 1 }}>
                            <Typography variant="body2" color="text.secondary">
                                Total Traces: {traces.length} | 
                                Total Value: {formatCurrency(traces.reduce((sum, trace) => sum + trace.value, 0))} | 
                                Total Tax: {formatCurrency(traces.reduce((sum, trace) => sum + trace.tax, 0))}
                            </Typography>
                        </Box>
                    )}
                </Box>
            </DialogContent>

            <DialogActions>
                <Button onClick={onClose} variant="outlined">
                    Close
                </Button>
            </DialogActions>
        </Dialog>
    );
};

export default PropertyTracesDialog;