import { useNavigate } from 'react-router-dom';
import { toast } from 'react-toastify';
import PermissionForm from '../components/PermissionForm';
import { requestPermission } from '../services/permissionService';
import type { CreatePermissionDto } from '../types/permission';

export default function RequestPermission() {
    const navigate = useNavigate();

    const handleSubmit = async (values: CreatePermissionDto) => {
        try {
            await requestPermission(values);
            toast.success('Permission requested successfully!');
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

    return (
        <PermissionForm
            title="Request Permission"
            onSubmit={handleSubmit}
        />
    );
};
