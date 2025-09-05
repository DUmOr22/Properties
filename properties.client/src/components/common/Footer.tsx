import React from "react";
import {
    Drawer,
    Stack,
    Typography
} from "@mui/material";

const Footer: React.FC = () => {
    return (
        <Drawer
            variant="permanent" anchor="bottom"
        PaperProps={{
            elevation: 3,
            sx: {
                position: 'fixed', bottom: 0, left: 0, right: 0
            }
        }}
    >
        <Stack spacing={3} direction="row"
            alignItems="center"
            justifyContent="center"
            sx={{ my: 2 }}>
            <Typography component="div" textAlign="center">
                &copy; {new Date().getFullYear()} Copyright:{' '}
                <a style={{ color: 'primary' }} href='https://github.com/DUmOr22' target="_blank" rel="noopener noreferrer">
                    Daniel Umbarila
                </a>
            </Typography>
        </Stack>
    </Drawer>
    )
}

export default Footer;