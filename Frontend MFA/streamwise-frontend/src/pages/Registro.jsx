import { useState } from 'react'
import { useNavigate, Link } from 'react-router-dom'
import api from '../api/axios'
import './Registro.css'

export default function Registro() {
  const [nombre, setNombre] = useState('')
  const [correo, setCorreo] = useState('')
  const [contrasena, setContrasena] = useState('')
  const [confirmarContrasena, setConfirmarContrasena] = useState('')
  const [loading, setLoading] = useState(false)
  const [error, setError] = useState('')
  const navigate = useNavigate()

  async function handleRegister() {
    setError('')

    if (!nombre.trim()) {
      setError('Por favor escribe tu nombre')
      return
    }
    if (!correo.trim()) {
      setError('Por favor escribe tu correo electrónico')
      return
    }
    if (!contrasena) {
      setError('Por favor crea una contraseña')
      return
    }
    if (contrasena !== confirmarContrasena) {
      setError('Las contraseñas no coinciden')
      return
    }

    setLoading(true)
    try {
      await api.post('/Usuarios', {
        Nombre: nombre,
        Correo: correo,
        Contrasena: contrasena,
        FechaRegistro: new Date().toISOString()
      })
      localStorage.removeItem('sw_user')
      navigate('/')
    } catch {
      setError('No se pudo crear la cuenta. Es posible que el correo ya esté registrado.')
    }
    setLoading(false)
  }

  return (
    <div className="register-wrapper">
      <div className="register-card">
        
        <div className="register-logo">
          Stream<span>Wise</span>
        </div>
        <div className="register-subtitle">Crear nueva cuenta</div>

        <label className="register-label">Nombre completo</label>
        <input
          className="register-input"
          placeholder="Tu nombre"
          value={nombre}
          onChange={e => setNombre(e.target.value)}
        />

        <label className="register-label">Correo electrónico</label>
        <input
          className="register-input"
          type="text"
          placeholder="usuario@correo.com"
          value={correo}
          onChange={e => setCorreo(e.target.value)}
          autoComplete="off"
        />

        <label className="register-label">Contraseña</label>
        <input
          className="register-input"
          type="password"
          placeholder="Crea una contraseña"
          value={contrasena}
          onChange={e => setContrasena(e.target.value)}
          autoComplete="new-password"
        />

        <label className="register-label">Confirmar contraseña</label>
        <input
          className="register-input"
          type="password"
          placeholder="Confirma tu contraseña"
          value={confirmarContrasena}
          onChange={e => setConfirmarContrasena(e.target.value)}
          autoComplete="off"
        />

        {error && <div className="register-error">{error}</div>}

        <button
          className="register-btn-primary"
          onClick={handleRegister}
          disabled={loading}
        >
          {loading ? 'Creando...' : 'Crear cuenta'}
        </button>

        <Link to="/" style={{ textDecoration: 'none' }}>
          <button className="register-btn-secondary">
            Ya tengo cuenta
          </button>
        </Link>
        
      </div>
    </div>
  )
}