
import { AppBar, Toolbar, Typography, Container, Box, Button } from '@mui/material';
import { Outlet, Link as RouterLink } from 'react-router-dom';

export default function Layout() {
    return (
        <Box sx={{ display: 'flex', flexDirection: 'column', minHeight: '100vh' }}>
            <AppBar position="static">
                <Toolbar>
                    <Typography variant="h6" component="div" sx={{ flexGrow: 1 }}>
                        N5Now Challenge
                    </Typography>
                    <Button color="inherit" component={RouterLink} to="/">
                        Permissions
                    </Button>
                    <Button color="inherit" component={RouterLink} to="/request">
                        Request Permission
                    </Button>
                </Toolbar>
            </AppBar>
            <Container component="main" sx={{ mt: 4, mb: 4, flex: 1 }}>
                <Outlet />
            </Container>
            <Box component="footer" sx={{ py: 3, px: 2, mt: 'auto', backgroundColor: (theme) => theme.palette.grey[200] }}>
                <Container maxWidth="sm">
                    <Typography variant="body2" color="text.secondary" align="center">
                        {'Copyright © '}
                        Challenge implemented by Sebastian Cuello
                        {' '}
                        {new Date().getFullYear()}
                        {'.'}
                    </Typography>
                </Container>
            </Box>
        </Box>
    );
};


