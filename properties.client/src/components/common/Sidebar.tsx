import React from 'react';
import { 
    Drawer, 
    List, 
    ListItem, 
    ListItemText, 
    ListItemIcon,
    Box,
    useTheme,
    useMediaQuery,
    Toolbar,
    Avatar,
    Typography,
    Divider
} from '@mui/material';
import { Link, useLocation } from 'react-router-dom';
import HomeIcon from '@mui/icons-material/Home';
import BusinessIcon from '@mui/icons-material/Business';
import PeopleIcon from '@mui/icons-material/People';

const DRAWER_WIDTH = 240;

interface SidebarProps {
    mobileOpen: boolean;
    onDrawerToggle: () => void;
}

const Sidebar: React.FC<SidebarProps> = ({ mobileOpen, onDrawerToggle }) => {
    const theme = useTheme();
    const isMobile = useMediaQuery(theme.breakpoints.down('md'));
    const location = useLocation();

    const menuItems = [
        { text: 'Home', icon: <HomeIcon />, path: '/' },
        { text: 'Properties', icon: <BusinessIcon />, path: '/properties' },
        { text: 'Owners', icon: <PeopleIcon />, path: '/owners' }
    ];

    const userInfo = {
        name: 'Jhon Doe',
        role: 'Administrator',
    };

    const isSelected = (path: string) => {
        if (path === '/' && location.pathname === '/') return true;
        if (path !== '/' && location.pathname.startsWith(path)) return true;
        return false;
    };

    const drawerContent = (
        <Box sx={{ 
            height: '100%', 
            display: 'flex', 
            flexDirection: 'column',
            overflow: 'hidden'
        }}>
            
            {isMobile &&
                <Toolbar />
            }
            
            <Box sx={{ 
                p: 3, 
                textAlign: 'center',
                backgroundColor: theme.palette.background.default
            }}>
                <Avatar 
                    sx={{ 
                        width: 64, 
                        height: 64, 
                        mx: 'auto', 
                        mb: 2,
                        backgroundColor: theme.palette.primary.main,
                        fontSize: '1.5rem',
                        fontWeight: 'bold'
                    }} />
                <Typography 
                    variant="h6" 
                    sx={{ 
                        fontWeight: 600,
                        color: theme.palette.text.primary,
                        mb: 0.5
                    }}
                >
                    {userInfo.name}
                </Typography>
                <Typography 
                    variant="body2" 
                    sx={{ 
                        color: theme.palette.primary.main,
                        fontWeight: 500
                    }}
                >
                    {userInfo.role}
                </Typography>
            </Box>

            <Divider />

            <List sx={{ 
                flexGrow: 1, 
                pt: 1,
                px: 1,
                overflow: 'auto'
            }}>
                {menuItems.map((item) => {
                    const selected = isSelected(item.path);
                    return (
                        <ListItem 
                            key={item.text}
                            component={Link} 
                            to={item.path}
                            onClick={isMobile ? onDrawerToggle : undefined}
                            sx={{
                                mb: 0.5,
                                borderRadius: 1,
                                width: '100%',
                                boxSizing: 'border-box',
                                backgroundColor: selected ? theme.palette.primary.main : 'transparent',
                                color: selected ? theme.palette.primary.contrastText : theme.palette.text.primary,
                                '&:hover': {
                                    backgroundColor: selected 
                                        ? theme.palette.primary.dark 
                                        : theme.palette.action.hover,
                                    color: selected ? theme.palette.primary.contrastText : theme.palette.text.primary,
                                },
                                '& .MuiListItemIcon-root': {
                                    color: selected ? theme.palette.primary.contrastText : theme.palette.text.secondary,
                                    minWidth: 40,
                                },
                                transition: theme.transitions.create(['background-color', 'color'], {
                                    duration: theme.transitions.duration.short,
                                })
                            }}
                        >
                            <ListItemIcon>
                                {item.icon}
                            </ListItemIcon>
                            <ListItemText 
                                primary={item.text}
                                primaryTypographyProps={{
                                    fontWeight: selected ? 600 : 400,
                                    noWrap: true
                                }}
                            />
                        </ListItem>
                    );
                })}
            </List>
        </Box>
    );

    return (
        <Box sx={{ display: 'flex' }}>
            {!isMobile && (
                <Drawer
                    variant="permanent"
                    anchor="left"
                    sx={{
                        width: DRAWER_WIDTH,
                        flexShrink: 0,
                        '& .MuiDrawer-paper': {
                            width: DRAWER_WIDTH,
                            boxSizing: 'border-box',
                            borderRight: `1px solid ${theme.palette.divider}`,
                            overflow: 'hidden',
                        },
                    }}
                >
                    {drawerContent}
                </Drawer>
            )}

            {isMobile && (
                <Drawer
                    variant="temporary"
                    anchor="left"
                    open={mobileOpen}
                    onClose={onDrawerToggle}
                    ModalProps={{
                        keepMounted: true,
                    }}
                    sx={{
                        '& .MuiDrawer-paper': {
                            width: DRAWER_WIDTH,
                            boxSizing: 'border-box',
                            overflow: 'hidden',
                        },
                    }}
                >
                    {drawerContent}
                </Drawer>
            )}
        </Box>
    );
};

export default Sidebar;