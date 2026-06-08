import { useState, useEffect } from 'react'
import { useNavigate, useParams } from 'react-router-dom'
import api from '../api/axios'
import BarraNav from '../components/BarraNav'
import { tipoEmoji, tipoBadgeLabel, tipoThumbBg, fmtYear } from '../components/Tarjeta'
import './Detalle.css'

export default function Detalle() {
  const { id } = useParams()
  const navigate = useNavigate()
  const [contenido, setContenido] = useState(null)
  const [cargando, setCargando] = useState(true)
  const [esFav, setEsFav] = useState(false)
  const [miCalificacion, setMiCalificacion] = useState(0)
  const [hoverCalificacion, setHoverCalificacion] = useState(0)

  const userStr = localStorage.getItem('sw_user')
  const user = userStr ? JSON.parse(userStr) : {}
  const userId = user.idUsuario || user.IdUsuario

  useEffect(() => {
    if (!userStr) { navigate('/'); return }
    if (!userId) {
      console.error('Usuario sin ID')
      navigate('/')
      return
    }
    cargarDetalle()
  }, [id])

  async function cargarDetalle() {
    setCargando(true)
    try {
      const [resC, resFav, resCal] = await Promise.all([
        api.get('/Contenidos/' + id),
        api.get(`/Favoritos/usuario/${userId}`).catch(() => ({ data: [] })),
        api.get(`/Calificaciones/usuario/${userId}`).catch(() => ({ data: [] })),
      ])
      
      setContenido(resC.data)
      
      const favIds = (resFav.data || []).map(f => f.idContenido || f.IdContenido)
      setEsFav(favIds.includes(parseInt(id)))
      
      const cal = (resCal.data || []).find(c => (c.idContenido || c.IdContenido) === parseInt(id))
      if (cal) setMiCalificacion(Number(cal.puntuacion || cal.Puntuacion))
    } catch (error) {
      console.error('Error cargando detalle:', error)
      navigate('/panel')
    }
    setCargando(false)
  }

  async function toggleFav() {
    if (!userId) return
    try {
      if (esFav) {
        await api.delete(`/Favoritos/usuario/${userId}/contenido/${id}`)
        setEsFav(false)
      } else {
        await api.post('/Favoritos', {
          idUsuario: userId,
          idContenido: parseInt(id)
        })
        setEsFav(true)
      }
    } catch (e) {
      console.error(e)
    }
  }

  async function setCalificacion(stars) {
    if (!userId) return
    try {
      if (miCalificacion > 0) {
        await api.patch(`/Calificaciones/usuario/${userId}/contenido/${id}`, {
          idUsuario: userId,
          idContenido: parseInt(id),
          puntuacion: stars
        })
      } else {
        await api.post('/Calificaciones', {
          idUsuario: userId,
          idContenido: parseInt(id),
          puntuacion: stars
        })
      }
      setMiCalificacion(stars)
    } catch (e) {
      console.error(e)
    }
  }

  if (cargando) return (
    <div className="detail-wrapper">
      <BarraNav />
      <div className="detail-message">Cargando...</div>
    </div>
  )

  if (!contenido) return null

  const titulo = contenido.titulo || contenido.Titulo
  const tipoContenido = contenido.tipoContenido || contenido.TipoContenido
  const fechaLanzamiento = contenido.fechaLanzamiento || contenido.FechaLanzamiento
  const nombreGenero = contenido.genero?.nombre || contenido.NombreGenero
  const promedioCalificacion = contenido.promedioCalificacion || contenido.PromedioCalificacion
  
  const coverArt = contenido.coverArt || contenido.CoverArt
  const descripcion = contenido.descripcion || contenido.Descripcion
  const artista = contenido.artista || contenido.Artista
  const album = contenido.album || contenido.Album
  const director = contenido.director || contenido.Director
  const elenco = contenido.elenco || contenido.Elenco
  const esPelicula = tipoBadgeLabel(tipoContenido) === 'Película'
  const esMusica = tipoBadgeLabel(tipoContenido) === 'Música'

  return (
    <div className="detail-wrapper">
      <BarraNav />
      <div className="detail-container">
        <div className="detail-layout">
          <div className="detail-poster" style={{ background: tipoThumbBg(tipoContenido) }}>
            {coverArt ? (
              <img src={coverArt} alt={titulo} />
            ) : (
              tipoEmoji(tipoContenido)
            )}
          </div>
          <div className="detail-info">
            <div className="detail-title">{titulo}</div>
            <div className="detail-meta">
              {fmtYear(fechaLanzamiento)} · {tipoBadgeLabel(tipoContenido)}{nombreGenero ? ' · ' + nombreGenero : ''}
            </div>
            {esMusica && (artista || album) && (
              <div className="detail-box-music">
                {artista && <span style={{ marginRight: 10 }}>🎤 Artista: <strong className="detail-box-strong">{artista}</strong></span>}
                {album && <span>💿 Álbum: <strong className="detail-box-strong">{album}</strong></span>}
              </div>
            )}
            {esPelicula && (director || elenco) && (
              <div className="detail-box-movie">
                {director && <div>🎬 Director: <strong className="detail-box-strong">{director}</strong></div>}
                {elenco && <div>🎭 Elenco: <strong className="detail-box-strong">{elenco}</strong></div>}
              </div>
            )}
            {promedioCalificacion > 0 && (
              <div className="detail-rating-avg">
                ⭐ Promedio: {Number(promedioCalificacion).toFixed(1)} / 5
              </div>
            )}
            {descripcion && (
              <div className="detail-description-container">
                <div className="detail-description-title">
                  {esMusica ? 'Acerca de la canción' : 'Sinopsis'}
                </div>
                {descripcion}
              </div>
            )}
            <div className="detail-stars">
              {[1,2,3,4,5].map(i => (
                <button
                  key={i}
                  className="detail-star-btn"
                  onClick={() => setCalificacion(i)}
                  onMouseEnter={() => setHoverCalificacion(i)}
                  onMouseLeave={() => setHoverCalificacion(0)}
                  style={{ 
                    color: i <= (hoverCalificacion || miCalificacion) ? '#f59e0b' : 'var(--text3)', 
                    transform: i <= hoverCalificacion ? 'scale(1.2)' : 'scale(1)' 
                  }}
                >★</button>
              ))}
            </div>
            <div className="detail-my-rating">
              {miCalificacion > 0 ? `Tu calificación: ${miCalificacion}/5` : 'Haz clic para calificar'}
            </div>
            <div className="detail-actions">
              <button
                onClick={toggleFav}
                className={`detail-btn-fav ${esFav ? 'active' : ''}`}
              >
                {esFav ? '♥ En favoritos' : '♡ Agregar a favoritos'}
              </button>
              <button
                onClick={() => navigate('/panel')}
                className="detail-btn-back"
              >
                ← Catálogo
              </button>
            </div>
          </div>
        </div>
      </div>
    </div>
  )
}