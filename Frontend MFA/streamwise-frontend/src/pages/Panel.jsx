import { useState, useEffect } from 'react'
import { useNavigate } from 'react-router-dom'
import api from '../api/axios'
import BarraNav from '../components/BarraNav'
import Tarjeta from '../components/Tarjeta'
import './Panel.css'

export default function Panel() {
  const [contenidos, setContenidos] = useState([])
  const [filtrados, setFiltrados] = useState([])
  const [cargando, setCargando] = useState(true)
  const [error, setError] = useState('')
  const [busqueda, setBusqueda] = useState('')
  const [tipoFiltro, setTipoFiltro] = useState('Mixto')
  const navigate = useNavigate()

  useEffect(() => {
    const user = localStorage.getItem('sw_user')
    if (!user) { navigate('/'); return }
    cargarContenidos()
  }, [])

  useEffect(() => {
    let resultado = contenidos

    if (tipoFiltro !== 'Mixto') {
      resultado = resultado.filter(c => {
        const valor = c.tipoContenido || c.TipoContenido
        
        if (tipoFiltro === 'Serie') {
          return ['Serie', 'Series', 'TV Show', 'tv', 'TV'].includes(valor)
        }
        
        return valor === tipoFiltro
      })
    }

    if (busqueda) {
      const q = busqueda.toLowerCase()
      resultado = resultado.filter(c => (c.titulo || c.Titulo || '').toLowerCase().includes(q))
    }

    setFiltrados(resultado)
  }, [contenidos, busqueda, tipoFiltro])

  async function cargarContenidos() {
    setCargando(true)
    try {
      const res = await api.get('/Contenidos')
      setContenidos(res.data)
    } catch {
      setError('No se pudo conectar con la API')
    }
    setCargando(false)
  }

  function handleBusqueda(e) {
    setBusqueda(e.target.value)
  }

  const tabBtn = (key, label) => (
    <button
      onClick={() => setTipoFiltro(key)}
      className={`dashboard-tab ${tipoFiltro === key ? 'active' : ''}`}
    >
      {label}
    </button>
  )

  return (
    <div className="dashboard-wrapper">
      <BarraNav />
      <div className="dashboard-content">
        
        <input
          className="dashboard-search"
          placeholder="🔍  Buscar título..."
          value={busqueda}
          onChange={handleBusqueda}
        />

        <div className="dashboard-filters">
          {tabBtn('Mixto', 'Todo')}
          {tabBtn('Pelicula', 'Películas')}
          {tabBtn('Serie', 'Series')}
          {tabBtn('Musica', 'Música')}
        </div>

        <div className="dashboard-title">
          Catálogo
        </div>

        {cargando && (
          <div className="dashboard-message">Cargando...</div>
        )}

        {error && (
          <div className="dashboard-message error">{error}</div>
        )}

        {!cargando && !error && (
          <div className="dashboard-grid">
            {filtrados.map(c => (
              <Tarjeta
                key={c.idContenido || c.IdContenido}
                contenido={c}
                onClick={() => navigate('/detalle/' + (c.idContenido || c.IdContenido))}
              />
            ))}
          </div>
        )}

        {!cargando && !error && filtrados.length === 0 && (
          <div className="dashboard-message">Sin resultados.</div>
        )}
      </div>
    </div>
  )
}