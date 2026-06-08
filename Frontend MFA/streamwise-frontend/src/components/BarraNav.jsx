import { useNavigate, useLocation } from 'react-router-dom'
import './BarraNav.css'

export default function BarraNavegacion() {
  const navigate = useNavigate()
  const location = useLocation()

  const user = JSON.parse(localStorage.getItem('sw_user') || '{}')
  
  const isAdmin = user.rol === 'Admin'

  function logout() {
    localStorage.removeItem('sw_user')
    navigate('/')
  }

  const getNavClass = (path) => {
    return `navbar-btn ${location.pathname === path ? 'active' : ''}`
  }

  return (
    <nav className="navbar">
      <div className="navbar-brand">
        Stream<span>Wise</span>
      </div>
      
      <div className="navbar-links">
        <button 
          className={getNavClass('/panel')} 
          onClick={() => navigate('/panel')}
        >
          Inicio
        </button>
        
        {!isAdmin && (
          <button 
            className={getNavClass('/favoritos')} 
            onClick={() => navigate('/favoritos')}
          >
            Favoritos
          </button>
        )}
        
        {isAdmin && (
          <button 
            className={getNavClass('/administrador')} 
            onClick={() => navigate('/administrador')}
          >
            Panel de administracion
          </button>
        )}
      </div>
      
      <div className="navbar-user">
        Hola, <strong className="navbar-user-name">{user.nombre || user.Nombre || '–'}</strong>
        {isAdmin && <span className="navbar-admin-badge">Administrador</span>}
      </div>
      
      <button className="navbar-logout" onClick={logout}>
        Salir
      </button>
    </nav>
  )
}