import React from 'react';
import {
    Typography,
} from '@mui/material';

const Home: React.FC = () => {
    return (
        <>
            <Typography 
                variant="h4" 
                component="h1"
                sx={{
                    fontWeight: 600,
                    color: 'primary.main',
                    fontSize: {
                        xs: '1.5rem',
                        sm: '2rem',
                        md: '2.5rem'
                    }
                }}
            >
                Welcome to the Property Management System
            </Typography>
            <Typography 
                variant="body1" 
                sx={{ 
                    color: 'text.secondary',
                    mt: 2,
                    fontSize: {
                        xs: '0.9rem',
                        sm: '1rem'
                    }
                }}
            >
                Manage your properties efficiently and effectively
            </Typography>
        </>
    );
};

export default Home;