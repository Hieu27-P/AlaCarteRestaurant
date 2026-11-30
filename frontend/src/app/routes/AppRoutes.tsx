import { Navigate, Route, Routes } from 'react-router-dom';
import AdminLayout from '../../components/layouts/AdminLayout';
import {
  CategoriesPage,
  CustomerMenuPage,
  MenuItemsPage,
  MenuOptionGroupsPage,
  MenuOptionsPage,
} from '../../features/menu';

function AppRoutes() {
  return (
    <Routes>
      <Route path="/" element={<CustomerMenuPage />} />
      <Route path="/admin" element={<AdminLayout />}>
        <Route index element={<Navigate to="/admin/categories" replace />} />
        <Route path="categories" element={<CategoriesPage />} />
        <Route path="menu-items" element={<MenuItemsPage />} />
        <Route path="menu-option-groups" element={<MenuOptionGroupsPage />} />
        <Route path="menu-options" element={<MenuOptionsPage />} />
      </Route>
      <Route path="*" element={<Navigate to="/" replace />} />
    </Routes>
  );
}

export default AppRoutes;
