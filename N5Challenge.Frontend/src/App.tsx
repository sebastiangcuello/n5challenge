import { BrowserRouter, Routes, Route } from 'react-router-dom';
import Layout from './layouts/Layout';
import Home from './pages/Home';
import RequestPermission from './pages/RequestPermission';
import ModifyPermission from './pages/ModifyPermission';

function App() {
  return (
    <BrowserRouter>
      <Routes>
        <Route path="/" element={<Layout />}>
          <Route index element={<Home />} />
          <Route path="request" element={<RequestPermission />} />
          <Route path="edit/:id" element={<ModifyPermission />} />
        </Route>
      </Routes>
    </BrowserRouter>
  );
}

export default App;
