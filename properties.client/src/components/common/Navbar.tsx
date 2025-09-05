import React, { useState } from 'react';
import { 
    AppBar, 
    Toolbar, 
    Typography, 
    Button, 
    IconButton,
    Menu,
    MenuItem,
    Box,
    useTheme,
    useMediaQuery,
    ListItemIcon,
    ListItemText
} from '@mui/material';
import MenuIcon from '@mui/icons-material/Menu';

const DRAWER_WIDTH = 240;

interface NavbarProps {
    onDrawerToggle?: () => void;
}

interface Language {
    code: string;
    name: string;
    flag: string;
}

const Navbar: React.FC<NavbarProps> = ({ onDrawerToggle }) => {
    const theme = useTheme();
    const isMobile = useMediaQuery(theme.breakpoints.down('md'));
    const [languageAnchorEl, setLanguageAnchorEl] = useState<null | HTMLElement>(null);
    const [currentLanguage, setCurrentLanguage] = useState<Language>({
        code: 'en',
        name: 'English',
        flag: '🇺🇸'
    });

    const languages: Language[] = [
        { code: 'es', name: 'Español', flag: '🇪🇸' },
        { code: 'en', name: 'English', flag: '🇺🇸' }
    ];

    const handleLanguageMenuOpen = (event: React.MouseEvent<HTMLElement>) => {
        setLanguageAnchorEl(event.currentTarget);
    };

    const handleLanguageMenuClose = () => {
        setLanguageAnchorEl(null);
    };

    const handleLanguageChange = (language: Language) => {
        setCurrentLanguage(language);
        setLanguageAnchorEl(null);
        // Aquí puedes agregar la lógica para cambiar el idioma de la aplicación
        console.log('Idioma cambiado a:', language.name);
    };

    return (
        <AppBar 
            position="fixed" 
            sx={{ 
                zIndex: theme.zIndex.drawer + 1,
                backgroundColor: theme.palette.primary.main,
                boxShadow: theme.shadows[4],
                ...((!isMobile) && {
                    width: `calc(100% - ${DRAWER_WIDTH}px)`,
                    ml: `${DRAWER_WIDTH}px`,
                })
            }}
        >
            <Toolbar>
                {isMobile && (
                    <IconButton
                        color="inherit"
                        aria-label="open drawer"
                        edge="start"
                        onClick={onDrawerToggle}
                        sx={{ mr: 2 }}
                    >
                        <MenuIcon />
                    </IconButton>
                )}

                <Typography 
                    variant="h6" 
                    component="div" 
                    sx={{ 
                        flexGrow: 1,
                        fontWeight: 600,
                        color: theme.palette.primary.contrastText
                    }}
                >
                    Property Management
                </Typography>

                <Box sx={{ display: 'flex', gap: 1, alignItems: 'center' }}>
                    <Button
                        color="inherit"
                        onClick={handleLanguageMenuOpen}
                        startIcon={<span style={{ fontSize: '1.2rem' }}>{currentLanguage.flag}</span>}
                        sx={{
                            textTransform: 'none',
                            fontWeight: 500,
                            ml: 1,
                            '&:hover': {
                                backgroundColor: theme.palette.action.hover,
                            }
                        }}
                    >
                        {currentLanguage.code.toUpperCase()}
                    </Button>
                </Box>

                <Menu
                    anchorEl={languageAnchorEl}
                    open={Boolean(languageAnchorEl)}
                    onClose={handleLanguageMenuClose}
                    anchorOrigin={{
                        vertical: 'bottom',
                        horizontal: 'right',
                    }}
                    transformOrigin={{
                        vertical: 'top',
                        horizontal: 'right',
                    }}
                >
                    {languages.map((language) => (
                        <MenuItem 
                            key={language.code}
                            onClick={() => handleLanguageChange(language)}
                            selected={language.code === currentLanguage.code}
                            sx={{
                                minWidth: 140,
                                '&:hover': {
                                    backgroundColor: theme.palette.action.hover,
                                },
                                '&.Mui-selected': {
                                    backgroundColor: theme.palette.action.selected,
                                }
                            }}
                        >
                            <ListItemIcon sx={{ minWidth: 'auto', mr: 2 }}>
                                <span style={{ fontSize: '1.2rem' }}>{language.flag}</span>
                            </ListItemIcon>
                            <ListItemText primary={language.name} />
                        </MenuItem>
                    ))}
                </Menu>
            </Toolbar>
        </AppBar>
    );
};

export default Navbar;