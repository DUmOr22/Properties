import React from 'react';
import {
    Box,
    TextField,
    IconButton,
    Paper,
    Typography,
    Collapse,
    Button,
    MenuItem,
    Select,
    FormControl,
    InputLabel
} from '@mui/material';
import {
    FilterList,
    Clear,
    Search,
    ExpandMore,
    ExpandLess
} from '@mui/icons-material';
import type { OwnerFilter } from '../../types/filters';

interface OwnerFiltersProps {
    filters: OwnerFilter;
    onFilterChange: (key: keyof OwnerFilter, value: any) => void;
    onClearFilters: () => void;
    onSearch: () => void;
    isLoading?: boolean;
}

const OwnerFilters: React.FC<OwnerFiltersProps> = ({
    filters,
    onFilterChange,
    onClearFilters,
    onSearch,
    isLoading = false
}) => {
    const [expanded, setExpanded] = React.useState(false);
    const [localAddress, setLocalAddress] = React.useState(filters.address || '');
    const [localBirthDateFrom, setLocalBirthDateFrom] = React.useState(filters.birthDateFrom || '');
    const [localBirthDateTo, setLocalBirthDateTo] = React.useState(filters.birthDateTo || '');

    React.useEffect(() => {
        setLocalAddress(filters.address || '');
    }, [filters.address]);

    React.useEffect(() => {
        setLocalBirthDateFrom(filters.birthDateFrom || '');
    }, [filters.birthDateFrom]);

    React.useEffect(() => {
        setLocalBirthDateTo(filters.birthDateTo || '');
    }, [filters.birthDateTo]);

    const handleAddressChange = (value: string) => {
        setLocalAddress(value);
        onFilterChange('address', value);
    };

    const handleAddressBlur = () => {
        if (localAddress !== filters.address) {
            onFilterChange('address', localAddress);
        }
    };

    const handleBirthDateFromChange = (value: string) => {
        setLocalBirthDateFrom(value);
        // Forzar actualización inmediata
        onFilterChange('birthDateFrom', value);
    };

    const handleBirthDateToChange = (value: string) => {
        setLocalBirthDateTo(value);
        // Forzar actualización inmediata
        onFilterChange('birthDateTo', value);
    };

    const handleBirthDateFromBlur = () => {
        // Asegurar sincronización al perder foco
        onFilterChange('birthDateFrom', localBirthDateFrom);
    };

    const handleBirthDateToBlur = () => {
        // Asegurar sincronización al perder foco
        onFilterChange('birthDateTo', localBirthDateTo);
    };
    return (
        <Paper sx={{ p: 2, mb: 2 }}>
            <Box sx={{ display: 'flex', alignItems: 'center', justifyContent: 'space-between' }}>
                <Typography variant="h6" sx={{ display: 'flex', alignItems: 'center' }}>
                    <FilterList sx={{ mr: 1 }} />
                    Filters
                </Typography>
                <Box>
                    <IconButton onClick={() => setExpanded(!expanded)}>
                        {expanded ? <ExpandLess /> : <ExpandMore />}
                    </IconButton>
                </Box>
            </Box>

            <Collapse in={expanded}>
                <Box sx={{ display: 'flex', flexWrap: 'wrap', mx: -1.5, mb: 3, mt: 1 }}>
                    <Box sx={{ width: { xs: '100%', md: '33.33%' }, p: 1.5 }}>
                        <TextField
                            fullWidth
                            label="Search"
                            value={filters.search || ''}
                            onChange={(e) => onFilterChange('search', e.target.value)}
                            placeholder="Search owners..."
                            InputProps={{
                                endAdornment: (
                                    <IconButton onClick={onSearch} disabled={isLoading}>
                                        <Search />
                                    </IconButton>
                                )
                            }}
                        />
                    </Box>

                    <Box sx={{ width: { xs: '100%', md: '33.33%' }, p: 1.5 }}>
                        <TextField
                            fullWidth
                            label="Name"
                            value={filters.name || ''}
                            onChange={(e) => onFilterChange('name', e.target.value)}
                            onKeyDown={(e) => {
                                if (e.key === 'Enter') {
                                    onSearch();
                                }
                            }}
                        />
                    </Box>

                    <Box sx={{ width: { xs: '100%', md: '33.33%' }, p: 1.5 }}>
                        <TextField
                            fullWidth
                            label="Address"
                            value={localAddress}
                            onChange={(e) => handleAddressChange(e.target.value)}
                            onBlur={handleAddressBlur}
                            onKeyDown={(e) => {
                                if (e.key === 'Enter') {
                                    onSearch();
                                }
                            }}
                        />
                    </Box>

                    <Box sx={{ width: { xs: '100%', md: '33.33%' }, p: 1.5 }}>
                        <TextField
                            fullWidth
                            label="Birth Date From"
                            type="date"
                            value={localBirthDateFrom}
                            onChange={(e) => handleBirthDateFromChange(e.target.value)}
                            onBlur={handleBirthDateFromBlur}
                            InputLabelProps={{ shrink: true }}
                            onKeyDown={(e) => {
                                if (e.key === 'Enter') {
                                    onSearch();
                                }
                            }}
                        />
                    </Box>

                    <Box sx={{ width: { xs: '100%', md: '33.33%' }, p: 1.5 }}>
                        <TextField
                            fullWidth
                            label="Birth Date To"
                            type="date"
                            value={localBirthDateTo}
                            onChange={(e) => handleBirthDateToChange(e.target.value)}
                            onBlur={handleBirthDateToBlur}
                            InputLabelProps={{ shrink: true }}
                            onKeyDown={(e) => {
                                if (e.key === 'Enter') {
                                    onSearch();
                                }
                            }}
                        />
                    </Box>

                    <Box sx={{ width: { xs: '100%', md: '33.33%' }, p: 1.5 }}>
                        <FormControl fullWidth>
                            <InputLabel>Sort By</InputLabel>
                            <Select
                                value={filters.sortBy || 'name'}
                                onChange={(e) => onFilterChange('sortBy', e.target.value)}
                                label="Sort By"
                            >
                                <MenuItem value="name">Name</MenuItem>
                                <MenuItem value="address">Address</MenuItem>
                                <MenuItem value="birthDate">Birth Date</MenuItem>
                                <MenuItem value="createdAt">Created Date</MenuItem>
                            </Select>
                        </FormControl>
                    </Box>

                    <Box sx={{ width: { xs: '100%', md: '33.33%' }, p: 1.5 }}>
                        <FormControl fullWidth>
                            <InputLabel>Order</InputLabel>
                            <Select
                                value={filters.sortOrder || 'asc'}
                                onChange={(e) => onFilterChange('sortOrder', e.target.value)}
                                label="Order"
                            >
                                <MenuItem value="asc">Ascending</MenuItem>
                                <MenuItem value="desc">Descending</MenuItem>
                            </Select>
                        </FormControl>
                    </Box>

                    <Box sx={{ width: { xs: '100%', md: '33.33%' }, p: 1.5 }}>
                        <FormControl fullWidth>
                            <InputLabel>Items per page</InputLabel>
                            <Select
                                value={filters.limit || 10}
                                onChange={(e) => onFilterChange('limit', e.target.value)}
                                label="Items per page"
                            >
                                <MenuItem value={5}>5</MenuItem>
                                <MenuItem value={10}>10</MenuItem>
                                <MenuItem value={25}>25</MenuItem>
                                <MenuItem value={50}>50</MenuItem>
                            </Select>
                        </FormControl>
                    </Box>

                    <Box sx={{ width: { xs: '100%', sm: '100%' }, p: 1.5 }}>
                        <Box sx={{ display: 'flex', gap:1, alignItems: 'center', height: '100%' }}>
                            <Button
                                fullWidth
                                variant="contained"
                                onClick={onSearch}
                                disabled={isLoading}
                                startIcon={<Search />}
                            >
                                Search
                            </Button>
                            <Button
                            fullWidth
                                variant="outlined"
                                onClick={onClearFilters}
                                startIcon={<Clear />}
                            >
                                Clear
                            </Button>
                        </Box>
                    </Box>
                </Box>
            </Collapse>
        </Paper>
    );
};

export default OwnerFilters;