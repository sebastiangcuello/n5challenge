import { useEffect, useState } from 'react';
import PermissionForm from '../components/PermissionForm';
import { updatePermission, getPermissions } from '../services/permissionService';
import type { UpdatePermissionDto, CreatePermissionDto } from '../types/permission';
import { useNavigate, useParams } from 'react-router-dom';
import { toast } from 'react-toastify';
import { CircularProgress, Box } from '@mui/material';

export default function ModifyPermission() {
    const navigate = useNavigate();
    const { id } = useParams<{ id: string }>();
    const [initialValues, setInitialValues] = useState<UpdatePermissionDto | undefined>(undefined);
    const [loading, setLoading] = useState(true);

    useEffect(() => {
        loadData();
    }, [id]);

    const loadData = async () => {
        setLoading(true);
        try {
            const permissions = await getPermissions();
            const permission = permissions.find(p => p.id === Number(id));
            if (permission) {
                setInitialValues({
                    id: permission.id,
                    nombreEmpleado: permission.nombreEmpleado,
                    apellidoEmpleado: permission.apellidoEmpleado,
                    tipoPermiso: permission.tipoPermiso,
                    fechaPermiso: permission.fechaPermiso
                });
            } else {
                toast.error('Permission not found');
                navigate('/');
            }
        } catch (error) {
            console.error(error);
            toast.error('Failed to load permission');
        } finally {
            setLoading(false);
        }
    };

    const handleSubmit = async (values: UpdatePermissionDto | CreatePermissionDto) => {
        if (!id) return;
        try {
            const updateDto: UpdatePermissionDto = {
                ...values,
                id: Number(id)
            };
            await updatePermission(Number(id), updateDto);
            toast.success('Permission updated successfully!');
            navigate('/');
        } catch (error: any) {
            if (error.validationMessage) {
                toast.error(error.validationMessage, {
                    style: {
                        whiteSpace: 'pre-line',
                        width: 'auto',
                        maxWidth: '500px'
                    }
                });
            } else {
                toast.error('Failed to update permission.');
            }
        }
    };

    if (loading) return <Box sx={{ display: 'flex', justifyContent: 'center', mt: 4 }}><CircularProgress /></Box>;

    return (
        <PermissionForm
            title="Modify Permission"
            initialValues={initialValues}
            onSubmit={handleSubmit}
        />
    );
};


