import React, { useState, useEffect } from 'react';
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
    InputLabel,
    Autocomplete
} from '@mui/material';
import {
    FilterList,
    Clear,
    Search,
    ExpandMore,
    ExpandLess
} from '@mui/icons-material';
import { fetchOwners } from '../../services/owners';
import type { PropertyFilter } from '../../types/filters';
import type { Owner } from '../../types';

interface PropertyFiltersProps {
    filters: PropertyFilter;
    onFilterChange: (key: keyof PropertyFilter, value: any) => void;
    onClearFilters: () => void;
    onSearch: () => void;
    isLoading?: boolean;
}

const PropertyFilters: React.FC<PropertyFiltersProps> = ({
    filters,
    onFilterChange,
    onClearFilters,
    onSearch,
    isLoading = false
}) => {
    const [expanded, setExpanded] = useState(false);
    const [owners, setOwners] = useState<Owner[]>([]);

    useEffect(() => {
        const loadOwners = async () => {
            try {
                const response = await fetchOwners({ page: 1, limit: 1000 });
                if (response.success) {
                    const ownersData = response.data.data || [];
                    setOwners(ownersData);
                }
            } catch (error) {
                console.error('Error loading owners:', error);
            }
        };
        loadOwners();
    }, []);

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
                <Box sx={{ display: 'flex', flexWrap: 'wrap', mx: -1.5, mb: 3 }}>
                    <Box sx={{ width: { xs: '100%', md: '33.33%' }, p: 1.5 }}>
                        <TextField
                            fullWidth
                            label="Search"
                            value={filters.search || ''}
                            onChange={(e) => onFilterChange('search', e.target.value)}
                            placeholder="Search properties..."
                            onKeyPress={(e) => e.key === 'Enter' && onSearch()}
                        />
                    </Box>

                    <Box sx={{ width: { xs: '100%', md: '33.33%' }, p: 1.5 }}>
                        <TextField
                            fullWidth
                            label="Name"
                            value={filters.name || ''}
                            onChange={(e) => onFilterChange('name', e.target.value)}
                        />
                    </Box>

                    <Box sx={{ width: { xs: '100%', md: '33.33%' }, p: 1.5 }}>
                        <TextField
                            fullWidth
                            label="Code Internal"
                            value={filters.codeInternal || ''}
                            onChange={(e) => onFilterChange('codeInternal', e.target.value)}
                        />
                    </Box>

                    <Box sx={{ width: { xs: '100%', md: '50%' }, p: 1.5 }}>
                        <TextField
                            fullWidth
                            label="Address"
                            value={filters.address || ''}
                            onChange={(e) => onFilterChange('address', e.target.value)}
                        />
                    </Box>

                    <Box sx={{ width: { xs: '100%', md: '50%' }, p: 1.5 }}>
                        <Autocomplete
                            options={owners}
                            getOptionLabel={(owner) => owner.name}
                            value={owners.find(o => o.id === filters.ownerId) || null}
                            onChange={(_, newValue) => onFilterChange('ownerId', newValue?.id || '')}
                            renderInput={(params) => (
                                <TextField {...params} label="Owner" fullWidth />
                            )}
                        />
                    </Box>

                    <Box sx={{ width: { xs: '100%', md: '25%' }, p: 1.5 }}>
                        <TextField
                            fullWidth
                            label="Price From"
                            type="number"
                            value={filters.priceFrom || ''}
                            onChange={(e) => onFilterChange('priceFrom', e.target.value ? Number(e.target.value) : undefined)}
                        />
                    </Box>

                    <Box sx={{ width: { xs: '100%', md: '25%' }, p: 1.5 }}>
                        <TextField
                            fullWidth
                            label="Price To"
                            type="number"
                            value={filters.priceTo || ''}
                            onChange={(e) => onFilterChange('priceTo', e.target.value ? Number(e.target.value) : undefined)}
                        />
                    </Box>

                    <Box sx={{ width: { xs: '100%', md: '25%' }, p: 1.5 }}>
                        <TextField
                            fullWidth
                            label="Year From"
                            type="number"
                            value={filters.yearFrom || ''}
                            onChange={(e) => onFilterChange('yearFrom', e.target.value ? Number(e.target.value) : undefined)}
                        />
                    </Box>

                    <Box sx={{ width: { xs: '100%', md: '25%' }, p: 1.5 }}>
                        <TextField
                            fullWidth
                            label="Year To"
                            type="number"
                            value={filters.yearTo || ''}
                            onChange={(e) => onFilterChange('yearTo', e.target.value ? Number(e.target.value) : undefined)}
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
                                <MenuItem value="price">Price</MenuItem>
                                <MenuItem value="year">Year</MenuItem>
                                <MenuItem value="codeInternal">Code Internal</MenuItem>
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

                    <Box sx={{ width: { xs: '100%', sm: '100%' }, p: 1.5 }}>
                        <Box sx={{ display: 'flex', gap: 1, alignItems: 'center' }}>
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

export default PropertyFilters;