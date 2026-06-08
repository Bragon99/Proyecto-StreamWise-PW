import { BrowserRouter, Routes, Route, Navigate } from 'react-router-dom'
import InicioSesion from './pages/InicioSesion'
import Registro from './pages/Registro'
import Panel from './pages/Panel'
import Detalle from './pages/Detalle'
import Favoritos from './pages/Favoritos'
import Administrador from './pages/Administrador'

function App() {
  return (
    <BrowserRouter>
      <Routes>
        <Route path="/" element={<InicioSesion />} />
        <Route path="/registro" element={<Registro />} />
        <Route path="/panel" element={<Panel />} />
        <Route path="/detalle/:id" element={<Detalle />} />
        <Route path="/favoritos" element={<Favoritos />} />
        <Route path="/administrador" element={<Administrador />} />
        <Route path="*" element={<Navigate to="/" />} />
      </Routes>
    </BrowserRouter>
  )
}

export default App