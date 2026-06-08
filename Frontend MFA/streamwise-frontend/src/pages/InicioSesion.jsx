import { useState } from 'react'
import { useNavigate, Link } from 'react-router-dom'
import api from '../api/axios'
import '../App.css'
import './InicioSesion.css'

export default function InicioSesion() {
  const [correo, setCorreo] = useState('')
  const [contrasena, setContrasena] = useState('')
  const [loading, setLoading] = useState(false)
  const [error, setError] = useState('')
  const navigate = useNavigate()

  async function handleLogin() {
    setError('')

    localStorage.removeItem('sw_user')

    if (!correo.trim()) {
      setError('Ingresa tu correo electrónico')
      return
    }
    if (!contrasena) {
      setError('Ingresa tu contraseña')
      return
    }

    const regexCorreo = /(?:[a-z0-9!#$%&'*+/=?^_`{|}~-]+(?:\.[a-z0-9!#$%&'*+/=?^_`{|}~-]+)*|"(?:[\x01-\x08\x0b\x0c\x0e-\x1f\x21\x23-\x5b\x5d-\x7f]|\\[\x01-\x09\x0b\x0c\x0e-\x7f])*")@(?:(?:[a-z0-9](?:[a-z0-9-]*[a-z0-9])?\.)+[a-z0-9](?:[a-z0-9-]*[a-z0-9])?|\[(?:(?:25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)\.){3}(?:25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?|[a-z0-9-]*[a-z0-9]:(?:[\x01-\x08\x0b\x0c\x0e-\x1f\x21-\x5a\x53-\x7f]|\\[\x01-\x09\x0b\x0c\x0e-\x7f])+)\])/
    if (!regexCorreo.test(correo)) {
      setError('El formato del correo no es válido')
      return
    }

    setLoading(true)
    try {
      const res = await api.post('/Usuarios/login', {
        correo: correo,
        contrasena: contrasena
      })
      
      if (res.data.usuario) {
        localStorage.setItem('sw_user', JSON.stringify(res.data.usuario))
        navigate('/panel')
      }
    } catch (error) {
      if (error.response?.status === 401) {
        setError('Correo o contraseña incorrectos')
      } else {
        setError('No se pudo conectar con la API')
      }
    }
    setLoading(false)
  }

  return (
    <div className="login-wrapper">
      <div className="login-card">
        
        <div className="login-logo">
          Stream<span>Wise</span>
        </div>
        <div className="login-subtitle">Plataforma multimedia</div>

        <label className="login-label">Correo electrónico</label>
        <input
          className="login-input"
          type="email"
          placeholder="usuario@correo.com"
          value={correo}
          onChange={e => setCorreo(e.target.value)}
          onKeyDown={e => e.key === 'Enter' && handleLogin()}
          autoComplete="off"
        />

        <label className="login-label">Contraseña</label>
        <input
          className="login-input"
          type="password"
          placeholder="********"
          value={contrasena}
          onChange={e => setContrasena(e.target.value)}
          onKeyDown={e => e.key === 'Enter' && handleLogin()}
          autoComplete="off"
        />

        {error && <div className="login-error">{error}</div>}

        <button
          className="login-btn-primary"
          onClick={handleLogin}
          disabled={loading}
        >
          {loading ? 'Verificando...' : 'Iniciar sesión'}
        </button>

        <Link to="/registro" style={{ textDecoration: 'none' }}>
          <button className="login-btn-secondary">
            Crear cuenta nueva
          </button>
        </Link>

      </div>
    </div>
  )
}