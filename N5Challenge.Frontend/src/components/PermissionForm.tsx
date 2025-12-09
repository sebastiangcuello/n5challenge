import { useState, useEffect, type ChangeEvent, type FormEvent } from 'react';
import {
    TextField, Button, Box, Typography, Paper, MenuItem, Stack
} from '@mui/material';
import type { CreatePermissionDto, UpdatePermissionDto } from '../types/permission';
import { useNavigate } from 'react-router-dom';

interface PermissionFormProps {
    initialValues?: UpdatePermissionDto;
    onSubmit: (values: CreatePermissionDto | UpdatePermissionDto) => Promise<void>;
    title: string;
}

export default function PermissionForm({ initialValues, onSubmit, title }: PermissionFormProps) {
    const navigate = useNavigate();
    const [formData, setFormData] = useState<CreatePermissionDto | UpdatePermissionDto>({
        id: 0,
        nombreEmpleado: '',
        apellidoEmpleado: '',
        tipoPermiso: 1,
        fechaPermiso: new Date().toISOString().split('T')[0]
    });

    useEffect(() => {
        if (initialValues) {
            setFormData({
                ...initialValues,
                fechaPermiso: new Date(initialValues.fechaPermiso).toISOString().split('T')[0]
            });
        }
    }, [initialValues]);

    const handleChange = (e: ChangeEvent<HTMLInputElement>) => {
        const { name, value } = e.target;
        setFormData(prev => ({
            ...prev,
            [name]: value
        }));
    };

    const handleSubmit = async (e: FormEvent) => {
        e.preventDefault();
        await onSubmit(formData);
    };

    return (
        <Paper sx={{ p: 4, maxWidth: 600, mx: 'auto' }}>
            <Typography variant="h5" gutterBottom>
                {title}
            </Typography>
            <Box component="form" onSubmit={handleSubmit} sx={{ mt: 2 }}>
                <Stack spacing={3}>
                    <Box sx={{ display: 'flex', gap: 2, flexDirection: { xs: 'column', sm: 'row' } }}>
                        <TextField
                            required
                            fullWidth
                            label="First Name"
                            name="nombreEmpleado"
                            value={formData.nombreEmpleado}
                            onChange={handleChange}
                        />
                        <TextField
                            required
                            fullWidth
                            label="Last Name"
                            name="apellidoEmpleado"
                            value={formData.apellidoEmpleado}
                            onChange={handleChange}
                        />
                    </Box>
                    <TextField
                        select
                        fullWidth
                        label="Permission Type"
                        name="tipoPermiso"
                        value={formData.tipoPermiso}
                        onChange={handleChange}
                    >
                        <MenuItem value={1}>Admin</MenuItem>
                        <MenuItem value={2}>User</MenuItem>
                        <MenuItem value={3}>Manager</MenuItem>
                    </TextField>
                    <TextField
                        required
                        fullWidth
                        type="date"
                        label="Permission Date"
                        name="fechaPermiso"
                        value={formData.fechaPermiso}
                        onChange={handleChange}
                        slotProps={{
                            inputLabel: {
                                shrink: true,
                            },
                        }}
                    />
                </Stack>
                <Box sx={{ mt: 3, display: 'flex', justifyContent: 'flex-end', gap: 2 }}>
                    <Button variant="outlined" onClick={() => navigate('/')}>
                        Cancel
                    </Button>
                    <Button type="submit" variant="contained">
                        Save
                    </Button>
                </Box>
            </Box>
        </Paper>
    );
};


