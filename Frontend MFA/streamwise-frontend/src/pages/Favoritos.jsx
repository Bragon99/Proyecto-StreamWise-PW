import { useState, useEffect } from 'react'
import { useNavigate } from 'react-router-dom'
import api from '../api/axios'
import BarraNav from '../components/BarraNav'
import Tarjeta from '../components/Tarjeta'
import './Favoritos.css'

export default function Favoritos() {
  const [favoritos, setFavoritos] = useState([])
  const [contenidos, setContenidos] = useState([])
  const [filtro, setFiltro] = useState('all')
  const [cargando, setCargando] = useState(true)
  const navigate = useNavigate()

  const user = JSON.parse(localStorage.getItem('sw_user') || '{}')
  const userId = user.idUsuario || user.IdUsuario

  useEffect(() => {
    if (!localStorage.getItem('sw_user')) { navigate('/'); return }
    if (!userId) {
      console.error('Usuario sin ID')
      setCargando(false)
      return
    }
    cargarDatos()
  }, [])

  async function cargarDatos() {
    setCargando(true)
    try {
      const [resFav, resCont] = await Promise.all([
        api.get(`/Favoritos/usuario/${userId}`),
        api.get('/Contenidos')
      ])
      
      setFavoritos(resFav.data)
      setContenidos(resCont.data)
    } catch (e) {
      console.error('Error cargando datos:', e)
    }
    setCargando(false)
  }

  function obtenerContenidosFav() {
    return favoritos
      .map(f => {
        const favId = f.idContenido || f.IdContenido
        return contenidos.find(c => {
          const contId = c.idContenido || c.IdContenido
          return favId === contId
        })
      })
      .filter(Boolean)
      .filter(c => {
        if (filtro === 'all') return true
        const tipo = c.tipoContenido || c.TipoContenido || ''
        const t = tipo.toLowerCase()
        if (filtro === 'Pelicula') return t.includes('pelicula')
        if (filtro === 'Musica') return t.includes('musica')
        if (filtro === 'Serie') return t.includes('serie')
        return true
      })
  }

  const items = obtenerContenidosFav()

  const getFilterClass = (key) => {
    return `favorites-filter-btn ${filtro === key ? 'active' : ''}`
  }

  return (
    <div className="favorites-wrapper">
      <BarraNav />
      <div className="favorites-content">
        <div className="favorites-filters">
          <button className={getFilterClass('all')} onClick={() => setFiltro('all')}>Todos</button>
          <button className={getFilterClass('Pelicula')} onClick={() => setFiltro('Pelicula')}>Películas</button>
          <button className={getFilterClass('Serie')} onClick={() => setFiltro('Serie')}>Series</button>
          <button className={getFilterClass('Musica')} onClick={() => setFiltro('Musica')}>Música</button>
        </div>

        <div className="favorites-title">
          Mis favoritos
        </div>

        {cargando && (
          <div className="favorites-message">Cargando...</div>
        )}

        {!cargando && items.length === 0 && (
          <div className="favorites-message">
            <div className="favorites-empty-icon">🎭</div>
            Sin favoritos aún.{' '}
            <span
              onClick={() => navigate('/panel')}
              className="favorites-empty-link"
            >
              Explorar catálogo →
            </span>
          </div>
        )}

        {!cargando && items.length > 0 && (
          <div className="favorites-grid">
            {items.map(c => {
              const contId = c.idContenido || c.IdContenido
              return (
                <Tarjeta
                  key={contId}
                  contenido={c}
                  onClick={() => navigate('/detalle/' + contId)}
                />
              )
            })}
          </div>
        )}
      </div>
    </div>
  )
}