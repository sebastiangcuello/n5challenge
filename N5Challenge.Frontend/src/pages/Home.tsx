
import { Typography, Box, Button } from '@mui/material';
import PermissionList from '../components/PermissionList';
import { Link as RouterLink } from 'react-router-dom';
import AddIcon from '@mui/icons-material/Add';

export default function Home() {
    return (
        <Box>
            <Box sx={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', mb: 3 }}>
                <Typography variant="h4" component="h1">
                    Permissions
                </Typography>
                <Button
                    variant="contained"
                    startIcon={<AddIcon />}
                    component={RouterLink}
                    to="/request"
                >
                    New Permission
                </Button>
            </Box>
            <PermissionList />
        </Box>
    );
};


