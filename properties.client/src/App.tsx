import React from 'react';
import { BrowserRouter as Router, Route, Routes } from 'react-router-dom';
import { ThemeProvider, createTheme } from '@mui/material/styles';
import CssBaseline from '@mui/material/CssBaseline';
import { GlobalStyles } from '@mui/material';
import Layout from './components/layout/Layout';
import Home from './pages/Home';
import Properties from './pages/Properties';
import Owners from './pages/Owners';

const theme = createTheme({
    palette: {
        mode: 'light',
        primary: {
            main: '#1976d2',
            light: '#42a5f5',
            dark: '#1565c0',
            contrastText: '#ffffff',
        },
        secondary: {
            main: '#dc004e',
            light: '#ff5983',
            dark: '#9a0036',
            contrastText: '#ffffff',
        },
        text: {
            primary: '#333333',
            secondary: '#666666',
        },
        action: {
            hover: 'rgba(25, 118, 210, 0.08)',
            selected: 'rgba(25, 118, 210, 0.12)',
        },
        background: {
            default: '#fafafa',
            paper: '#ffffff',
        },
        divider: 'rgba(0, 0, 0, 0.12)',
    },
});

const globalStyles = (
    <GlobalStyles
        styles={{
            '*': {
                boxSizing: 'border-box',
            },
            'html': {
                width: '100%',
                height: '100%',
                margin: 0,
                padding: 0,
            },
            'body': {
                width: '100%',
                height: '100%',
                margin: 0,
                padding: 0,
                overflow: 'hidden',
            },
            '#root': {
                width: '100%',
                height: '100vh',
                margin: 0,
                padding: 0,
            },
        }}
    />
);

const App: React.FC = () => {
    return (
        <ThemeProvider theme={theme}>
            <CssBaseline />
            {globalStyles}
            <Router>
                <Layout>
                    <Routes>
                        <Route path="/" element={<Home />} />
                        <Route path="/properties" element={<Properties />} />
                        <Route path="/owners" element={<Owners />} />
                    </Routes>
                </Layout>
            </Router>
        </ThemeProvider>
    );
};

export default App;