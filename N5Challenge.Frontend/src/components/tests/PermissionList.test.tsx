import { render, screen, waitFor } from '@testing-library/react';
import PermissionList from '../PermissionList';
import { BrowserRouter } from 'react-router-dom';
import { vi } from 'vitest';
import * as permissionService from '../../services/permissionService';

// Mock the permission service
vi.mock('../../services/permissionService');

describe('PermissionList', () => {
    const mockPermissions = [
        {
            id: 1,
            nombreEmpleado: 'Test',
            apellidoEmpleado: 'User',
            tipoPermiso: 1,
            fechaPermiso: '2023-01-01T00:00:00',
            permissionType: { id: 1, descripcion: 'Admin' }
        },
        {
            id: 2,
            nombreEmpleado: 'Jane',
            apellidoEmpleado: 'Doe',
            tipoPermiso: 2,
            fechaPermiso: '2023-02-01T00:00:00',
            permissionType: { id: 2, descripcion: 'User' }
        }
    ];

    beforeEach(() => {
        vi.resetAllMocks();
    });

    const renderComponent = () => {
        return render(
            <BrowserRouter>
                <PermissionList />
            </BrowserRouter>
        );
    };

    it('renders loading state initially', () => {
        // Return a promise that never resolves immediately to check loading state
        vi.spyOn(permissionService, 'getPermissions').mockReturnValue(new Promise(() => { }));
        renderComponent();
        expect(screen.getByRole('progressbar')).toBeInTheDocument();
    });

    it('renders permission list when data loads', async () => {
        vi.spyOn(permissionService, 'getPermissions').mockResolvedValue(mockPermissions);
        renderComponent();

        await waitFor(() => {
            expect(screen.getByText('Test')).toBeInTheDocument();
            expect(screen.getByText('Jane')).toBeInTheDocument();
            expect(screen.getByText('Admin')).toBeInTheDocument();
        });
    });

    it('renders empty state message when no permissions found', async () => {
        vi.spyOn(permissionService, 'getPermissions').mockResolvedValue([]);
        renderComponent();

        await waitFor(() => {
            expect(screen.getByText(/no permissions found/i)).toBeInTheDocument();
        });
    });
});
