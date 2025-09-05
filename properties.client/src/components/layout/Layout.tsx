import React, { useState } from 'react';
import { Box, Card, CardContent } from '@mui/material';
import Navbar from '../common/Navbar';
import Sidebar from '../common/Sidebar';
import Footer from '../common/Footer';

interface LayoutProps {
    children: React.ReactNode;
}

const Layout: React.FC<LayoutProps> = ({ children }) => {
    const [mobileOpen, setMobileOpen] = useState(false);

    const handleDrawerToggle = () => {
        setMobileOpen(!mobileOpen);
    };

    return (
        <Box sx={{ display: 'flex', height: '100vh', overflow: 'hidden', width: '100%' }}>
            <Navbar onDrawerToggle={handleDrawerToggle} />
            <Sidebar mobileOpen={mobileOpen} onDrawerToggle={handleDrawerToggle} />
                <Box 
                    sx={{ 
                        width: '100%',
                        height: '100%',
                        display: 'flex',
                        justifyContent: 'center',
                        pt: 10,
                        pb: 10,
                    }}
                >
                    <Card 
                        sx={{ 
                            width: '100%',
                            maxWidth: {
                                xs: '90%',
                                sm: '80%',
                                md: '60%',
                                lg: '50%'
                            },
                            overflowY: 'auto',
                            maxHeight: '100%',
                            boxShadow: 3,
                            borderRadius: 2,
                        }}
                    >
                        <CardContent 
                            sx={{ 
                                p: { xs: 3, sm: 4, md: 5 },
                                textAlign: 'center'
                            }}
                        >
                            {children}
                        </CardContent>
                    </Card>
                </Box>
            <Footer />
        </Box>
    );
};

export default Layout;