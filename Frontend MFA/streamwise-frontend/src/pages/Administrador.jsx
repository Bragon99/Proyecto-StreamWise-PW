import { useState, useEffect } from 'react'
import { useNavigate } from 'react-router-dom'
import api from '../api/axios'
import BarraNav from '../components/BarraNav'
import './Administrador.css'

export default function Administrador() {
  const [tab, setTab] = useState('contenidos')
  const [usuarios, setUsuarios] = useState([])
  const [contenidos, setContenidos] = useState([])
  const [generos, setGeneros] = useState([])
  const [loading, setLoading] = useState(false)
  const navigate = useNavigate()

  const [modalU, setModalU] = useState({ open: false, editId: null, nombre: '', correo: '', rol: 'Admin' })
  const [modalC, setModalC] = useState({ open: false, editId: null, titulo: '', tipo: 'Pelicula', genero: 1, fecha: '', artista: '', album: '', coverArt: '', descripcion: '', director: '', elenco: '' })

  useEffect(() => {
    const user = localStorage.getItem('sw_user')
    if (!user) { navigate('/'); return }
    loadGeneros()
    loadUsuarios()
    loadContenidos()
  }, [])

  const loadGeneros = async () => { try { setGeneros((await api.get('/Generos')).data) } catch(e) { console.error(e) } }
  
  const loadUsuarios = async () => { setLoading(true); try { setUsuarios((await api.get('/Usuarios')).data) } catch(e) {}; setLoading(false) }
  
  const loadContenidos = async () => { setLoading(true); try { setContenidos((await api.get('/Contenidos')).data) } catch(e) {}; setLoading(false) }

  const deleteUsuario = async (id) => {
    if (!confirm('¿Eliminar este usuario? Esta acción no se puede deshacer')) return
    try { 
      await api.delete(`/Usuarios/${id}`)
      loadUsuarios()
      alert('Usuario eliminado correctamente')
    } catch(e) { 
      alert('Error al eliminar el usuario')
    }
  }

  const saveUsuario = async () => {
    try {
      if (modalU.editId) {
        await api.patch(`/Usuarios/${modalU.editId}`, { 
          IdUsuario: modalU.editId, 
          nombre: modalU.nombre, 
          correo: modalU.correo, 
          rol: modalU.rol, 
          contrasena: '123456' 
        })
      } else {
        await api.post('/Usuarios', { 
          nombre: modalU.nombre, 
          correo: modalU.correo, 
          contrasena: '123456', 
          rol: 'Admin' 
        })
      }
      setModalU({ ...modalU, open: false })
      loadUsuarios()
    } catch(e) { alert('Error al guardar el usuario') }
  }

  const saveContenido = async () => {
    const body = {
      titulo: modalC.titulo,
      tipoContenido: modalC.tipo,
      idGenero: parseInt(modalC.genero),
      fechaLanzamiento: modalC.fecha ? new Date(modalC.fecha).toISOString() : null,
      coverArt: modalC.coverArt,
      descripcion: modalC.descripcion,
      director: modalC.director,
      elenco: modalC.elenco
    }
    if (modalC.tipo === 'Musica') {
      body.artista = modalC.artista
      body.album = modalC.album
    }
    try {
      if (modalC.editId) {
        await api.patch(`/Contenidos/${modalC.editId}`, { ...body, idContenido: modalC.editId })
      } else {
        await api.post('/Contenidos', body)
      }
      setModalC({ ...modalC, open: false })
      loadContenidos()
    } catch(e) { alert('Error al guardar el contenido') }
  }

  const deleteContenido = async (id) => {
    if (!confirm('¿Eliminar este contenido?')) return
    try { await api.delete(`/Contenidos/${id}`); loadContenidos() } catch(e) { alert('Error al eliminar') }
  }

  return (
    <div className="admin-wrapper">
      <BarraNav />
      <div style={{ display: 'flex', justifyContent: 'center', alignItems: 'center', minHeight: 'calc(100vh - 52px)' }}>
        <div className="admin-content" style={{ width: '100%', maxWidth: '1400px', margin: '0 auto', padding: '1.5rem' }}>
          
          <div className="admin-tabs" style={{ justifyContent: 'flex-start' }}>
            <button onClick={() => setTab('contenidos')} className={`admin-tab-btn ${tab === 'contenidos' ? 'active' : ''}`}>Contenidos</button>
            <button onClick={() => setTab('usuarios')} className={`admin-tab-btn ${tab === 'usuarios' ? 'active' : ''}`}>Usuarios</button>
          </div>

          {tab === 'usuarios' && (
            <>
              <div className="admin-header">
                <h2 className="admin-title">Gestión de usuarios</h2>
                <button className="admin-btn-primary" onClick={() => setModalU({ open: true, editId: null, nombre: '', correo: '', rol: 'Admin' })}>
                  + Nuevo administrador
                </button>
              </div>
              <div className="admin-table-wrapper">
                <table className="admin-table usuarios" style={{ margin: '0 auto' }}>
                  <thead>
                    <tr>
                      {['ID', 'Nombre', 'Correo', 'Rol', 'Registro', 'Acciones'].map(h => <th key={h} className="admin-th">{h}</th>)}
                    </tr>
                  </thead>
                  <tbody>
                    {loading ? (
                      <tr><td colSpan={6} style={{ textAlign: 'center', padding: '2rem' }}>Cargando...</td></tr>
                    ) : (
                      usuarios.map(u => (
                        <tr key={u.idUsuario || u.IdUsuario} className="admin-tr">
                          <td className="admin-td id">#{u.idUsuario || u.IdUsuario}</td>
                          <td className="admin-td main">{u.nombre || u.Nombre}</td>
                          <td className="admin-td">{u.correo || u.Correo}</td>
                          <td className="admin-td">
                            <span className={`admin-badge ${(u.rol || u.Rol) === 'Admin' ? 'admin' : 'user'}`}>
                              {u.rol || u.Rol || 'Usuario'}
                            </span>
                          </td>
                          <td className="admin-td">
                            {u.fechaRegistro ? new Date(u.fechaRegistro).toLocaleDateString('es-MX') : '–'}
                          </td>
                          <td className="admin-td">
                            <button className="admin-action-btn" onClick={() => setModalU({ 
                              open: true, 
                              editId: u.idUsuario || u.IdUsuario, 
                              nombre: u.nombre || u.Nombre, 
                              correo: u.correo || u.Correo, 
                              rol: u.rol || u.Rol || 'Usuario' 
                            })}>Editar</button>
                            <button className="admin-action-btn delete" onClick={() => deleteUsuario(u.idUsuario || u.IdUsuario)}>Eliminar</button>
                          </td>
                        </tr>
                      ))
                    )}
                  </tbody>
                </table>
              </div>
            </>
          )}

          {tab === 'contenidos' && (
            <>
              <div className="admin-header">
                <h2 className="admin-title">Gestión de contenidos</h2>
                <button className="admin-btn-primary" onClick={() => setModalC({ 
                  open: true, editId: null, titulo: '', tipo: 'Pelicula', genero: 1, fecha: '', 
                  artista: '', album: '', coverArt: '', descripcion: '', director: '', elenco: '' 
                })}>+ Agregar contenido</button>
              </div>
              <div className="admin-table-wrapper">
                <table className="admin-table contenidos" style={{ margin: '0 auto' }}>
                  <thead>
                    <tr>
                      {['ID', 'Título', 'Tipo', 'Género', 'Año', '⭐', 'Acciones'].map(h => <th key={h} className="admin-th">{h}</th>)}
                    </tr>
                  </thead>
                  <tbody>
                    {loading ? (
                      <tr><td colSpan={7} style={{ textAlign: 'center', padding: '2rem' }}>Cargando...</td></tr>
                    ) : (
                      contenidos.map(c => (
                        <tr key={c.idContenido || c.IdContenido} className="admin-tr">
                          <td className="admin-td id">#{c.idContenido || c.IdContenido}</td>
                          <td className="admin-td main">{c.titulo || c.Titulo}</td>
                          <td className="admin-td">{c.tipoContenido || c.TipoContenido}</td>
                          <td className="admin-td">{c.genero?.nombre || '–'}</td>
                          <td className="admin-td">{c.fechaLanzamiento ? new Date(c.fechaLanzamiento).getFullYear() : '–'}</td>
                          <td className="admin-td rating">{c.promedioCalificacion ? Number(c.promedioCalificacion).toFixed(1) : '–'}</td>
                          <td className="admin-td">
                            <button className="admin-action-btn" onClick={() => setModalC({ 
                              open: true, 
                              editId: c.idContenido || c.IdContenido, 
                              titulo: c.titulo || c.Titulo, 
                              tipo: c.tipoContenido || c.TipoContenido, 
                              genero: c.idGenero || c.IdGenero, 
                              fecha: c.fechaLanzamiento?.split('T')[0] || '', 
                              artista: c.artista || '', 
                              album: c.album || '', 
                              coverArt: c.coverArt || '', 
                              descripcion: c.descripcion || '', 
                              director: c.director || '', 
                              elenco: c.elenco || '' 
                            })}>Editar</button>
                            <button className="admin-action-btn delete" onClick={() => deleteContenido(c.idContenido || c.IdContenido)}>Eliminar</button>
                          </td>
                        </tr>
                      ))
                    )}
                  </tbody>
                </table>
              </div>
            </>
          )}
        </div>
      </div>

      {modalU.open && (
        <div className="admin-modal-overlay">
          <div className="admin-modal-container" style={{ maxWidth: 400 }}>
            <h3 className="admin-modal-title">{modalU.editId ? 'Editar usuario' : 'Agregar administrador'}</h3>
            <label className="admin-label">Nombre</label>
            <input className="admin-input" value={modalU.nombre} onChange={e => setModalU({ ...modalU, nombre: e.target.value })} />
            <label className="admin-label">Correo</label>
            <input className="admin-input" value={modalU.correo} onChange={e => setModalU({ ...modalU, correo: e.target.value })} />
            {modalU.editId && (
              <>
                <label className="admin-label">Rol</label>
                <select className="admin-input" value={modalU.rol} onChange={e => setModalU({ ...modalU, rol: e.target.value })}>
                  <option value="Usuario">Usuario</option>
                  <option value="Admin">Admin</option>
                </select>
              </>
            )}
            <div className="admin-modal-actions">
              <button className="admin-btn-save" onClick={saveUsuario}>Guardar</button>
              <button className="admin-btn-cancel" onClick={() => setModalU({ ...modalU, open: false })}>Cancelar</button>
            </div>
          </div>
        </div>
      )}

      {modalC.open && (
        <div className="admin-modal-overlay">
          <div className="admin-modal-container">
            <h3 className="admin-modal-title">{modalC.editId ? 'Editar contenido' : 'Crear contenido'}</h3>
            <label className="admin-label">Título</label>
            <input className="admin-input" value={modalC.titulo} onChange={e => setModalC({ ...modalC, titulo: e.target.value })} />
            <label className="admin-label">URL de la Portada</label>
            <input className="admin-input" value={modalC.coverArt} onChange={e => setModalC({ ...modalC, coverArt: e.target.value })} placeholder="https://ejemplo.com/imagen.jpg" />
            <label className="admin-label">Descripción</label>
            <textarea className="admin-input textarea" value={modalC.descripcion} onChange={e => setModalC({ ...modalC, descripcion: e.target.value })} />
            <label className="admin-label">Tipo</label>
            <select className="admin-input" value={modalC.tipo} onChange={e => setModalC({ ...modalC, tipo: e.target.value })}>
              <option value="Pelicula">Película</option>
              <option value="Serie">Serie</option>
              <option value="Musica">Música</option>
            </select>
            {modalC.tipo === 'Musica' && (
              <>
                <label className="admin-label">Artista</label>
                <input className="admin-input" value={modalC.artista} onChange={e => setModalC({ ...modalC, artista: e.target.value })} />
                <label className="admin-label">Álbum</label>
                <input className="admin-input" value={modalC.album} onChange={e => setModalC({ ...modalC, album: e.target.value })} />
              </>
            )}
            {(modalC.tipo === 'Pelicula' || modalC.tipo === 'Serie') && (
              <>
                <label className="admin-label">Director</label>
                <input className="admin-input" value={modalC.director} onChange={e => setModalC({ ...modalC, director: e.target.value })} />
                <label className="admin-label">Elenco</label>
                <input className="admin-input" value={modalC.elenco} onChange={e => setModalC({ ...modalC, elenco: e.target.value })} />
              </>
            )}
            <label className="admin-label">Género</label>
            <select className="admin-input" value={modalC.genero} onChange={e => setModalC({ ...modalC, genero: e.target.value })}>
              {generos.map(g => <option key={g.idGenero || g.IdGenero} value={g.idGenero || g.IdGenero}>{g.nombre || g.Nombre}</option>)}
            </select>
            <label className="admin-label">Fecha de lanzamiento</label>
            <input className="admin-input" type="date" value={modalC.fecha} onChange={e => setModalC({ ...modalC, fecha: e.target.value })} />
            <div className="admin-modal-actions">
              <button className="admin-btn-save" onClick={saveContenido}>Guardar</button>
              <button className="admin-btn-cancel" onClick={() => setModalC({ ...modalC, open: false })}>Cancelar</button>
            </div>
          </div>
        </div>
      )}
    </div>
  )
}