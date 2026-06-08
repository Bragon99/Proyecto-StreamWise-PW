import './Tarjeta.css'

export function tipoEmoji(tipo) {
  const t = (tipo || '').toLowerCase()
  if (t.includes('pelicula')) return '🎬'
  if (t.includes('musica'))   return '🎵'
  if (t.includes('serie'))    return '📺'
  return '🎭'
}

export function tipoBadgeLabel(tipo) {
  const t = (tipo || '').toLowerCase()
  if (t.includes('pelicula')) return 'Película'
  if (t.includes('musica'))   return 'Música'
  if (t.includes('serie'))    return 'Serie'
  return tipo || 'Contenido'
}

export function tipoBadgeColor(tipo) {
  const t = (tipo || '').toLowerCase()
  if (t.includes('pelicula')) return { background:'#f97316', color:'#ffffff' }
  if (t.includes('musica'))   return { background:'#3b82f6', color:'#ffffff' }
  if (t.includes('serie'))    return { background:'#ef4444', color:'#ffffff' }
  return { background:'var(--surface2)', color:'var(--text2)' }
}

export function tipoThumbBg(tipo) {
  const t = (tipo || '').toLowerCase()
  if (t.includes('pelicula')) return 'linear-gradient(135deg,#4a1c00,#7a3a00)'
  if (t.includes('musica'))   return 'linear-gradient(135deg,#00264d,#004080)'
  if (t.includes('serie'))    return 'linear-gradient(135deg,#4a0000,#800000)'
  return 'var(--surface2)'
}

export function fmtYear(fecha) {
  if (!fecha) return '–'
  try { return new Date(fecha).getFullYear() } catch { return '–' }
}

export default function Tarjeta({ contenido, onClick }) {
  const { 
    titulo, 
    tipoContenido, 
    fechaLanzamiento, 
    genero, 
    promedioCalificacion,
    coverArt, 
    artista   
  } = contenido

  const nombreGenero = genero?.nombre || ''

  return (
    <div className="media-card" onClick={onClick}>
      
      <div className="media-card-img-wrapper" style={{ background: tipoThumbBg(tipoContenido) }}>
        {coverArt ? (
          <img src={coverArt} alt={titulo} className="media-card-img" />
        ) : (
          tipoEmoji(tipoContenido)
        )}
      </div>

      <div className="media-card-content">
        <div>
          <span className="media-card-badge" style={tipoBadgeColor(tipoContenido)}>
            {tipoBadgeLabel(tipoContenido)}
          </span>
        </div>

        <div className="media-card-title">
          {titulo || 'Sin título'}
        </div>

        <div className="media-card-info">
          {tipoBadgeLabel(tipoContenido) === 'Música' && artista && (
            <span className="media-card-artist">
              {artista}
            </span>
          )}
          {fmtYear(fechaLanzamiento)}{nombreGenero ? ' · ' + nombreGenero : ''}
        </div>

        {promedioCalificacion > 0 && (
          <div className="media-card-rating">
            {'★'.repeat(Math.round(promedioCalificacion))}{'☆'.repeat(5 - Math.round(promedioCalificacion))} {Number(promedioCalificacion).toFixed(1)}
          </div>
        )}
      </div>
    </div>
  )
}