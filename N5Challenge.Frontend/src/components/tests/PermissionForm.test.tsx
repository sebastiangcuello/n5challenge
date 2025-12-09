import { render, screen, fireEvent, waitFor } from '@testing-library/react';
import PermissionForm from '../PermissionForm';
import { BrowserRouter } from 'react-router-dom';
import { vi } from 'vitest';

describe('PermissionForm', () => {
    const mockSubmit = vi.fn();

    beforeEach(() => {
        mockSubmit.mockClear();
    });

    const renderComponent = (props: any = {}) => {
        return render(
            <BrowserRouter>
                <PermissionForm title="Test Form" onSubmit={mockSubmit} {...props} />
            </BrowserRouter>
        );
    };

    it('renders correctly with title', () => {
        renderComponent();
        expect(screen.getByText('Test Form')).toBeInTheDocument();
        expect(screen.getByLabelText(/first name/i)).toBeInTheDocument();
        expect(screen.getByLabelText(/last name/i)).toBeInTheDocument();
    });

    it('validates required fields', async () => {
        renderComponent();

        const saveButton = screen.getByRole('button', { name: /save/i });
        fireEvent.click(saveButton);

        expect(mockSubmit).not.toHaveBeenCalled();
    });

    it('calls onSubmit when form is valid', async () => {
        renderComponent();

        const firstNameInput = screen.getByLabelText(/first name/i);
        const lastNameInput = screen.getByLabelText(/last name/i);
        const dateInput = screen.getByLabelText(/permission date/i);

        fireEvent.change(firstNameInput, { target: { value: 'John' } });
        fireEvent.change(lastNameInput, { target: { value: 'Doe' } });
        fireEvent.change(dateInput, { target: { value: '2023-01-01' } });

        const saveButton = screen.getByRole('button', { name: /save/i });
        fireEvent.click(saveButton);

        await waitFor(() => {
            expect(mockSubmit).toHaveBeenCalledTimes(1);
            expect(mockSubmit).toHaveBeenCalledWith({
                nombreEmpleado: 'John',
                apellidoEmpleado: 'Doe',
                tipoPermiso: 1,
                fechaPermiso: '2023-01-01',
                id: 0
            });
        });
    });
});
