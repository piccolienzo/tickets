<script setup>
import { ref, onMounted, computed } from 'vue';
import { api } from '../services/api';

// Datos globales
const tickets = ref([]);
const developers = ref([]);
const projects = ref([]);
const workspaces = ref([]);
const analysts = ref([]);

// Estado del UI
const loading = ref(true);
const error = ref(null);
const filterWorkspace = ref('');
const filterProject = ref('');
const filterDeveloper = ref('');

// Control de Modales
const showCreateModal = ref(false);
const showDetailModal = ref(false);
const selectedTicket = ref(null);

// Formulario de Creación/Edición
const isEditing = ref(false);
const ticketForm = ref({
  id: '',
  titulo: '',
  descripcion: '',
  tipo: 'Feature',
  prioridad: 'Media',
  estado: 'ToDo',
  workspaceId: '',
  projectId: '',
  developerId: '',
  analystId: '',
  notasSql: ''
});

// Columnas del Kanban
const columns = [
  { id: 'Backlog', nombre: 'Backlog', icon: '📥' },
  { id: 'ToDo', nombre: 'Por Hacer', icon: '📝' },
  { id: 'InProgress', nombre: 'En Progreso', icon: '⚡' },
  { id: 'InReview', nombre: 'En Revisión', icon: '👁️' },
  { id: 'Done', nombre: 'Terminado', icon: '✅' }
];

const fetchData = async () => {
  try {
    loading.value = true;
    error.value = null;
    const [tix, devs, projs, wks, ans] = await Promise.all([
      api.tickets.getAll(),
      api.developers.getAll(),
      api.projects.getAll(),
      api.workspaces.getAll(),
      api.analysts.getAll()
    ]);
    tickets.value = tix;
    developers.value = devs;
    projects.value = projs;
    workspaces.value = wks;
    analysts.value = ans;
  } catch (err) {
    console.error(err);
    error.value = 'No se pudieron cargar los datos de la pizarra Kanban. Verifique el backend.';
  } finally {
    loading.value = false;
  }
};

onMounted(fetchData);

// Filtrado dinámico de proyectos basado en el espacio de trabajo seleccionado en el form o filtros
const filteredProjectsForFilter = computed(() => {
  if (!filterWorkspace.value) return projects.value;
  return projects.value.filter(p => p.workspaceId === filterWorkspace.value);
});

const filteredProjectsForForm = computed(() => {
  if (!ticketForm.value.workspaceId) return [];
  return projects.value.filter(p => p.workspaceId === ticketForm.value.workspaceId);
});

// Tickets filtrados
const filteredTickets = computed(() => {
  return tickets.value.filter(t => {
    const matchWorkspace = !filterWorkspace.value || t.workspaceId === filterWorkspace.value;
    const matchProject = !filterProject.value || t.projectId === filterProject.value;
    const matchDeveloper = !filterDeveloper.value || t.developerId === filterDeveloper.value;
    return matchWorkspace && matchProject && matchDeveloper;
  });
});

// Relación de Datos Auxiliares
const getDeveloperName = (id) => developers.value.find(d => d.id === id)?.nombre || 'Sin asignar';
const getAnalystName = (id) => analysts.value.find(a => a.id === id)?.nombre || 'Sin asignar';
const getProjectName = (id) => projects.value.find(p => p.id === id)?.nombre || 'Sin Proyecto';
const getWorkspaceName = (id) => workspaces.value.find(w => w.id === id)?.nombre || 'Sin Espacio';

// Agrupar tickets por columna
const getTicketsByColumn = (columnId) => {
  return filteredTickets.value.filter(t => t.estado === columnId);
};

// Abrir modal de creación
const openCreateModal = () => {
  isEditing.value = false;
  ticketForm.value = {
    id: '',
    titulo: '',
    descripcion: '',
    tipo: 'Feature',
    prioridad: 'Media',
    estado: 'ToDo',
    workspaceId: workspaces.value[0]?.id || '',
    projectId: '',
    developerId: '',
    analystId: '',
    notasSql: ''
  };
  // Autocompletar el primer proyecto si está disponible
  if (ticketForm.value.workspaceId) {
    const projs = projects.value.filter(p => p.workspaceId === ticketForm.value.workspaceId);
    ticketForm.value.projectId = projs[0]?.id || '';
  }
  showCreateModal.value = true;
};

// Abrir detalle del ticket
const openDetailModal = (ticket) => {
  selectedTicket.value = ticket;
  showDetailModal.value = true;
};

// Cambiar a modo edición en el detalle
const enableEditMode = () => {
  isEditing.value = true;
  ticketForm.value = { ...selectedTicket.value };
  showDetailModal.value = false;
  showCreateModal.value = true;
};

// Guardar ticket
const saveTicket = async () => {
  try {
    loading.value = true;
    if (isEditing.value) {
      await api.tickets.update(ticketForm.value.id, ticketForm.value);
    } else {
      await api.tickets.create(ticketForm.value);
    }
    showCreateModal.value = false;
    await fetchData();
  } catch (err) {
    alert('Error al guardar el ticket: ' + err.message);
  } finally {
    loading.value = false;
  }
};

// Eliminar ticket
const deleteTicket = async (id) => {
  if (confirm('¿Está seguro de que desea eliminar este requerimiento?')) {
    try {
      loading.value = true;
      await api.tickets.delete(id);
      showDetailModal.value = false;
      await fetchData();
    } catch (err) {
      alert('Error al eliminar: ' + err.message);
    } finally {
      loading.value = false;
    }
  }
};

// Mover ticket entre estados directamente
const moveTicket = async (ticket, direction) => {
  const stateOrder = ['Backlog', 'ToDo', 'InProgress', 'InReview', 'Done'];
  const currentIndex = stateOrder.indexOf(ticket.estado);
  const nextIndex = currentIndex + direction;

  if (nextIndex >= 0 && nextIndex < stateOrder.length) {
    const nextState = stateOrder[nextIndex];
    const updatedTicket = { ...ticket, estado: nextState };
    try {
      loading.value = true;
      await api.tickets.update(ticket.id, updatedTicket);
      await fetchData();
    } catch (err) {
      alert('Error al actualizar el estado: ' + err.message);
    } finally {
      loading.value = false;
    }
  }
};

// Limpiar filtros
const clearFilters = () => {
  filterWorkspace.value = '';
  filterProject.value = '';
  filterDeveloper.value = '';
};

// Copiar al Portapapeles las Notas SQL
const copySql = (text) => {
  navigator.clipboard.writeText(text);
  alert('¡Script SQL copiado al portapapeles!');
};
</script>

<template>
  <div class="kanban-view">
    <div class="kanban-header">
      <div class="title-section">
        <h1>Tablero Kanban</h1>
        <p class="subtitle">Administre requerimientos, prioridades y ejecuciones de código SQL.</p>
      </div>
      <button @click="openCreateModal" class="btn btn-primary">
        <span>➕</span> Nuevo Ticket
      </button>
    </div>

    <!-- Barra de Filtros -->
    <div class="filters-bar glass-panel animate-fade">
      <div class="filter-group">
        <label>Espacio de Trabajo</label>
        <select v-model="filterWorkspace" @change="filterProject = ''" class="input-control">
          <option value="">Todos los Espacios</option>
          <option v-for="wk in workspaces" :key="wk.id" :value="wk.id">{{ wk.nombre }}</option>
        </select>
      </div>

      <div class="filter-group">
        <label>Proyecto/Microservicio</label>
        <select v-model="filterProject" class="input-control">
          <option value="">Todos los Proyectos</option>
          <option v-for="proj in filteredProjectsForFilter" :key="proj.id" :value="proj.id">
            {{ proj.nombre }}
          </option>
        </select>
      </div>

      <div class="filter-group">
        <label>Desarrollador</label>
        <select v-model="filterDeveloper" class="input-control">
          <option value="">Todos los Desarrolladores</option>
          <option v-for="dev in developers" :key="dev.id" :value="dev.id">{{ dev.nombre }}</option>
        </select>
      </div>

      <div class="filter-actions">
        <button @click="clearFilters" class="btn btn-secondary btn-sm" style="height: 40px; margin-top: 1.5rem;">
          Limpiar Filtros
        </button>
      </div>
    </div>

    <!-- Tablero Principal -->
    <div v-if="loading && tickets.length === 0" class="loading-state">
      <div class="spinner"></div>
      <p>Cargando pizarra Kanban...</p>
    </div>

    <div v-else class="kanban-board">
      <div v-for="col in columns" :key="col.id" class="kanban-column glass-panel">
        <div class="column-header">
          <div class="col-title-group">
            <span class="col-icon">{{ col.icon }}</span>
            <h3>{{ col.nombre }}</h3>
          </div>
          <span class="col-count">{{ getTicketsByColumn(col.id).length }}</span>
        </div>

        <div class="column-cards-container">
          <div 
            v-for="ticket in getTicketsByColumn(col.id)" 
            :key="ticket.id" 
            class="ticket-card glass-panel"
            :class="{ 
              'active-in-progress': ticket.estado === 'InProgress',
              'glow-critical': ticket.prioridad === 'Critica'
            }"
            @click="openDetailModal(ticket)"
          >
            <div class="ticket-card-header">
              <span class="badge priority-badge" :class="'priority-' + ticket.prioridad.toLowerCase()">
                {{ ticket.prioridad }}
              </span>
              <span class="badge type-badge">{{ ticket.tipo }}</span>
            </div>

            <h4 class="ticket-card-title">{{ ticket.titulo }}</h4>

            <p class="ticket-card-project">
              <span class="project-tag">🧩 {{ getProjectName(ticket.projectId) }}</span>
            </p>

            <div class="ticket-card-footer">
              <div class="assigned-avatar" :title="'Asignado a: ' + getDeveloperName(ticket.developerId)">
                👤 {{ getDeveloperName(ticket.developerId).split(' ')[0] }}
              </div>
              
              <!-- Si hay notas de SQL, mostrar etiqueta -->
              <span v-if="ticket.notasSql" class="sql-indicator" title="Tiene script SQL">💾 SQL</span>
            </div>

            <!-- Acciones rápidas de movimiento (detiene la propagación del click para no abrir el modal) -->
            <div class="card-move-actions" @click.stop>
              <button 
                @click="moveTicket(ticket, -1)" 
                :disabled="ticket.estado === 'Backlog'"
                class="move-btn"
                title="Mover a estado anterior"
              >
                ◀
              </button>
              <button 
                @click="moveTicket(ticket, 1)" 
                :disabled="ticket.estado === 'Done'"
                class="move-btn"
                title="Mover a siguiente estado"
              >
                ▶
              </button>
            </div>
          </div>

          <div v-if="getTicketsByColumn(col.id).length === 0" class="empty-column-placeholder">
            Arrastre o cree tickets aquí.
          </div>
        </div>
      </div>
    </div>

    <!-- MODAL DE CREACIÓN / EDICIÓN -->
    <div v-if="showCreateModal" class="modal-overlay">
      <div class="modal-content glass-panel animate-fade">
        <div class="modal-header">
          <h2>{{ isEditing ? 'Editar Requerimiento' : 'Nuevo Requerimiento' }}</h2>
          <button @click="showCreateModal = false" class="close-btn">&times;</button>
        </div>

        <form @submit.prevent="saveTicket" class="modal-form">
          <div class="form-group">
            <label>Título del Requerimiento *</label>
            <input v-model="ticketForm.titulo" type="text" required class="input-control" placeholder="Ej: Implementar Login con 2FA">
          </div>

          <div class="form-row-2">
            <div class="form-group">
              <label>Tipo de Tarea</label>
              <select v-model="ticketForm.tipo" class="input-control">
                <option value="Feature">Feature (Nueva Funcionalidad)</option>
                <option value="Bug">Bug (Corrección de error)</option>
                <option value="Tarea DDBB">Tarea de Base de Datos</option>
                <option value="Ejecucion SQL">Ejecución de Código SQL</option>
              </select>
            </div>

            <div class="form-group">
              <label>Prioridad</label>
              <select v-model="ticketForm.prioridad" class="input-control">
                <option value="Baja">Baja</option>
                <option value="Media">Media</option>
                <option value="Alta">Alta</option>
                <option value="Critica">Crítica (🚨)</option>
              </select>
            </div>
          </div>

          <div class="form-row-2">
            <div class="form-group">
              <label>Espacio de Trabajo *</label>
              <select 
                v-model="ticketForm.workspaceId" 
                @change="ticketForm.projectId = ''" 
                required 
                class="input-control"
              >
                <option value="" disabled>Seleccione Espacio</option>
                <option v-for="wk in workspaces" :key="wk.id" :value="wk.id">{{ wk.nombre }}</option>
              </select>
            </div>

            <div class="form-group">
              <label>Proyecto/Microservicio *</label>
              <select v-model="ticketForm.projectId" required class="input-control">
                <option value="" disabled>Seleccione Aplicación</option>
                <option v-for="proj in filteredProjectsForForm" :key="proj.id" :value="proj.id">
                  {{ proj.nombre }} ({{ proj.tipo }})
                </option>
              </select>
            </div>
          </div>

          <div class="form-row-2">
            <div class="form-group">
              <label>Desarrollador Responsable</label>
              <select v-model="ticketForm.developerId" class="input-control">
                <option value="">Sin asignar (Disponible en tablero)</option>
                <option v-for="dev in developers" :key="dev.id" :value="dev.id">{{ dev.nombre }}</option>
              </select>
            </div>

            <div class="form-group">
              <label>Analista Funcional de Seguimiento</label>
              <select v-model="ticketForm.analystId" class="input-control">
                <option value="">Sin analista asignado</option>
                <option v-for="an in analysts" :key="an.id" :value="an.id">{{ an.nombre }}</option>
              </select>
            </div>
          </div>

          <div class="form-group">
            <label>Descripción del Requerimiento</label>
            <textarea v-model="ticketForm.descripcion" rows="3" class="input-control" placeholder="Detalle qué es lo que se solicita..."></textarea>
          </div>

          <!-- Sección SQL para Ejecuciones o Base de Datos -->
          <div v-if="ticketForm.tipo === 'Ejecucion SQL' || ticketForm.tipo === 'Tarea DDBB'" class="form-group animate-fade">
            <label>Script SQL / Script de Consola (Opcional)</label>
            <textarea 
              v-model="ticketForm.notasSql" 
              rows="4" 
              class="input-control code-font" 
              placeholder="-- Escriba su script SQL aquí o comandos para la ejecución..."
            ></textarea>
          </div>

          <div class="form-actions">
            <button type="button" @click="showCreateModal = false" class="btn btn-secondary">Cancelar</button>
            <button type="submit" class="btn btn-primary">{{ isEditing ? 'Guardar Cambios' : 'Crear Ticket' }}</button>
          </div>
        </form>
      </div>
    </div>

    <!-- MODAL DE DETALLE DEL TICKET -->
    <div v-if="showDetailModal && selectedTicket" class="modal-overlay">
      <div class="modal-content glass-panel animate-fade modal-wide">
        <div class="modal-header">
          <div class="detail-header-title">
            <div class="detail-badges">
              <span class="badge priority-badge" :class="'priority-' + selectedTicket.prioridad.toLowerCase()">
                {{ selectedTicket.prioridad }}
              </span>
              <span class="badge type-badge">{{ selectedTicket.tipo }}</span>
              <span class="badge state-badge" :style="{ backgroundColor: `var(--color-${selectedTicket.estado.toLowerCase()})`, color: '#fff' }">
                Estado: {{ selectedTicket.estado }}
              </span>
            </div>
            <h2>{{ selectedTicket.titulo }}</h2>
          </div>
          <button @click="showDetailModal = false" class="close-btn">&times;</button>
        </div>

        <div class="modal-body detail-body">
          <div class="detail-main">
            <h3>Descripción</h3>
            <p class="description-text">{{ selectedTicket.descripcion || 'Sin descripción detallada.' }}</p>

            <!-- Bloque de SQL si existe -->
            <div v-if="selectedTicket.notasSql" class="sql-view-container">
              <div class="sql-view-header">
                <span>💾 Script SQL Asociado</span>
                <button @click="copySql(selectedTicket.notasSql)" class="btn btn-secondary btn-sm" style="padding: 0.2rem 0.5rem; font-size: 0.7rem;">
                  Copiar Código
                </button>
              </div>
              <pre class="sql-code"><code>{{ selectedTicket.notasSql }}</code></pre>
            </div>
          </div>

          <div class="detail-sidebar glass-panel">
            <h4>Detalles de Gestión</h4>
            
            <div class="sidebar-item">
              <span class="sidebar-label">Espacio de Trabajo:</span>
              <span class="sidebar-value">{{ getWorkspaceName(selectedTicket.workspaceId) }}</span>
            </div>

            <div class="sidebar-item">
              <span class="sidebar-label">Proyecto / MS:</span>
              <span class="sidebar-value">{{ getProjectName(selectedTicket.projectId) }}</span>
            </div>

            <div class="sidebar-item">
              <span class="sidebar-label">Desarrollador:</span>
              <span class="sidebar-value font-highlight">👤 {{ getDeveloperName(selectedTicket.developerId) }}</span>
            </div>

            <div class="sidebar-item">
              <span class="sidebar-label">Analista Funcional:</span>
              <span class="sidebar-value">👤 {{ getAnalystName(selectedTicket.analystId) }}</span>
            </div>

            <div class="sidebar-item" style="border: none; padding-bottom: 0;">
              <span class="sidebar-label">Creado el:</span>
              <span class="sidebar-value">{{ new Date(selectedTicket.createdAt).toLocaleDateString() }}</span>
            </div>
          </div>
        </div>

        <div class="modal-footer detail-footer">
          <button @click="deleteTicket(selectedTicket.id)" class="btn btn-danger">Eliminar Requerimiento</button>
          <div class="footer-right-actions">
            <button @click="showDetailModal = false" class="btn btn-secondary">Cerrar</button>
            <button @click="enableEditMode" class="btn btn-primary">Editar Ticket</button>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<style scoped>
.kanban-view {
  display: flex;
  flex-direction: column;
  gap: 1.5rem;
}

.kanban-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
}

.title-section h1 {
  font-size: 2.2rem;
  font-weight: 800;
  margin-bottom: 0.2rem;
  background: linear-gradient(135deg, #fff 0%, #cbd5e1 100%);
  -webkit-background-clip: text;
  -webkit-text-fill-color: transparent;
}

.subtitle {
  color: var(--text-muted);
  font-size: 0.95rem;
}

/* Barra de Filtros */
.filters-bar {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(200px, 1fr)) auto;
  gap: 1.25rem;
  padding: 1.25rem;
  align-items: flex-end;
}

.filter-group {
  display: flex;
  flex-direction: column;
  gap: 0.5rem;
}

.filter-group label {
  font-size: 0.8rem;
  color: var(--text-muted);
  font-weight: 500;
}

/* Tablero Kanban */
.kanban-board {
  display: grid;
  grid-template-columns: repeat(5, 1fr);
  gap: 1.2rem;
  align-items: start;
  min-height: 60vh;
}

.kanban-column {
  background: rgba(15, 23, 42, 0.4);
  padding: 1rem;
  border-radius: 12px;
  display: flex;
  flex-direction: column;
  gap: 1rem;
  max-height: 80vh;
}

.column-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  border-bottom: 1px solid rgba(255, 255, 255, 0.05);
  padding-bottom: 0.75rem;
}

.col-title-group {
  display: flex;
  align-items: center;
  gap: 0.4rem;
}

.col-title-group h3 {
  font-size: 1.05rem;
  font-weight: 600;
}

.col-icon {
  font-size: 1.1rem;
}

.col-count {
  font-size: 0.75rem;
  background: rgba(255, 255, 255, 0.08);
  padding: 0.2rem 0.5rem;
  border-radius: 20px;
  color: var(--text-muted);
  font-weight: 600;
}

.column-cards-container {
  display: flex;
  flex-direction: column;
  gap: 0.8rem;
  overflow-y: auto;
  flex: 1;
  padding-right: 2px;
}

/* Cards de Requerimiento */
.ticket-card {
  padding: 1rem;
  background: rgba(30, 41, 59, 0.35);
  border: 1px solid rgba(255, 255, 255, 0.06);
  border-radius: 10px;
  cursor: pointer;
  display: flex;
  flex-direction: column;
  gap: 0.75rem;
  transition: all 0.2s ease;
  position: relative;
}

.ticket-card:hover {
  transform: translateY(-2px);
  border-color: rgba(139, 92, 246, 0.3);
  background: rgba(30, 41, 59, 0.6);
  box-shadow: 0 4px 15px rgba(0, 0, 0, 0.15);
}

.ticket-card.active-in-progress {
  border-left: 3px solid var(--color-in-progress);
}

.ticket-card.glow-critical {
  border-color: rgba(239, 68, 68, 0.25);
  box-shadow: 0 0 10px rgba(239, 68, 68, 0.05);
}

.ticket-card-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
}

.priority-badge {
  font-size: 0.6rem;
}

.priority-baja { background: rgba(100, 116, 139, 0.15); color: #94a3b8; }
.priority-media { background: rgba(59, 130, 246, 0.15); color: #60a5fa; }
.priority-alta { background: rgba(249, 115, 22, 0.15); color: #fb923c; }
.priority-critica { background: rgba(239, 68, 68, 0.15); color: #f87171; }

.type-badge {
  font-size: 0.6rem;
  background: rgba(255, 255, 255, 0.05);
  color: var(--text-muted);
}

.ticket-card-title {
  font-size: 0.95rem;
  font-weight: 600;
  line-height: 1.35;
  color: var(--text-main);
  word-break: break-word;
}

.ticket-card-project {
  display: flex;
  align-items: center;
}

.project-tag {
  font-size: 0.75rem;
  color: var(--text-muted);
  background: rgba(255, 255, 255, 0.03);
  padding: 0.2rem 0.5rem;
  border-radius: 6px;
  overflow: hidden;
  text-overflow: ellipsis;
  white-space: nowrap;
  max-width: 100%;
}

.ticket-card-footer {
  display: flex;
  justify-content: space-between;
  align-items: center;
  font-size: 0.75rem;
  border-top: 1px solid rgba(255, 255, 255, 0.03);
  padding-top: 0.6rem;
  color: var(--text-muted);
}

.assigned-avatar {
  background: rgba(255, 255, 255, 0.04);
  padding: 0.15rem 0.4rem;
  border-radius: 4px;
}

.sql-indicator {
  background: rgba(6, 182, 212, 0.15);
  color: var(--accent-cyan);
  padding: 0.15rem 0.4rem;
  border-radius: 4px;
  font-weight: 600;
}

/* Acciones de Movimiento Rápidas */
.card-move-actions {
  display: flex;
  justify-content: space-between;
  gap: 0.5rem;
  opacity: 0;
  transition: opacity 0.2s ease;
  margin-top: 0.4rem;
  border-top: 1px dashed rgba(255, 255, 255, 0.05);
  padding-top: 0.4rem;
}

.ticket-card:hover .card-move-actions {
  opacity: 1;
}

.move-btn {
  background: rgba(255, 255, 255, 0.05);
  border: 1px solid rgba(255, 255, 255, 0.08);
  color: var(--text-muted);
  border-radius: 4px;
  padding: 0.15rem 0.4rem;
  font-size: 0.7rem;
  cursor: pointer;
  flex: 1;
  transition: all 0.15s ease;
}

.move-btn:hover:not(:disabled) {
  background: rgba(139, 92, 246, 0.2);
  color: #fff;
  border-color: rgba(139, 92, 246, 0.4);
}

.move-btn:disabled {
  opacity: 0.3;
  cursor: not-allowed;
}

.empty-column-placeholder {
  border: 1px dashed rgba(255, 255, 255, 0.04);
  border-radius: 10px;
  padding: 2rem 1rem;
  text-align: center;
  color: var(--text-dim);
  font-size: 0.75rem;
}

/* Modales CSS */
.modal-overlay {
  position: fixed;
  top: 0;
  left: 0;
  width: 100vw;
  height: 100vh;
  background: rgba(0, 0, 0, 0.6);
  backdrop-filter: blur(8px);
  display: flex;
  align-items: center;
  justify-content: center;
  z-index: 1000;
  padding: 1rem;
}

.modal-content {
  width: 100%;
  max-width: 600px;
  background: hsl(222, 47%, 8%);
  padding: 2rem;
  position: relative;
  max-height: 90vh;
  overflow-y: auto;
}

.modal-wide {
  max-width: 850px;
}

.modal-header {
  display: flex;
  justify-content: space-between;
  align-items: flex-start;
  margin-bottom: 1.5rem;
  border-bottom: 1px solid rgba(255, 255, 255, 0.08);
  padding-bottom: 1rem;
}

.close-btn {
  background: none;
  border: none;
  font-size: 1.8rem;
  color: var(--text-muted);
  cursor: pointer;
  transition: color 0.2s ease;
}

.close-btn:hover {
  color: #fff;
}

.modal-form {
  display: flex;
  flex-direction: column;
  gap: 1.25rem;
}

.form-group {
  display: flex;
  flex-direction: column;
  gap: 0.4rem;
}

.form-group label {
  font-size: 0.85rem;
  font-weight: 500;
  color: var(--text-muted);
}

.form-row-2 {
  display: grid;
  grid-template-columns: 1fr 1fr;
  gap: 1.25rem;
}

.form-actions {
  display: flex;
  justify-content: flex-end;
  gap: 1rem;
  margin-top: 1rem;
  border-top: 1px solid rgba(255, 255, 255, 0.08);
  padding-top: 1.25rem;
}

.code-font {
  font-family: 'Consolas', 'Monaco', monospace;
  font-size: 0.85rem;
}

/* Modal Detalle Ticket */
.detail-header-title {
  display: flex;
  flex-direction: column;
  gap: 0.5rem;
}

.detail-badges {
  display: flex;
  gap: 0.5rem;
}

.state-badge {
  font-size: 0.65rem;
}

.detail-body {
  display: grid;
  grid-template-columns: 2fr 1fr;
  gap: 2rem;
  margin-bottom: 1.5rem;
}

.detail-main {
  display: flex;
  flex-direction: column;
  gap: 1.2rem;
}

.description-text {
  color: var(--text-muted);
  font-size: 0.95rem;
  white-space: pre-wrap;
  line-height: 1.6;
}

.sql-view-container {
  margin-top: 1rem;
  border: 1px solid rgba(6, 182, 212, 0.2);
  border-radius: 10px;
  overflow: hidden;
}

.sql-view-header {
  background: rgba(6, 182, 212, 0.1);
  padding: 0.5rem 1rem;
  display: flex;
  justify-content: space-between;
  align-items: center;
  font-size: 0.8rem;
  color: var(--accent-cyan);
  font-weight: 600;
  border-bottom: 1px solid rgba(6, 182, 212, 0.15);
}

.sql-code {
  padding: 1rem;
  background: rgba(0, 0, 0, 0.4);
  color: #a5f3fc;
  font-family: 'Consolas', 'Monaco', monospace;
  font-size: 0.85rem;
  overflow-x: auto;
}

.detail-sidebar {
  padding: 1.25rem;
  background: rgba(255, 255, 255, 0.02);
  height: fit-content;
  display: flex;
  flex-direction: column;
  gap: 1.1rem;
}

.detail-sidebar h4 {
  font-size: 0.95rem;
  border-bottom: 1px solid rgba(255, 255, 255, 0.05);
  padding-bottom: 0.5rem;
  margin-bottom: 0.25rem;
  color: var(--text-main);
}

.sidebar-item {
  display: flex;
  flex-direction: column;
  gap: 0.25rem;
  border-bottom: 1px dashed rgba(255, 255, 255, 0.04);
  padding-bottom: 0.6rem;
}

.sidebar-label {
  font-size: 0.75rem;
  color: var(--text-dim);
}

.sidebar-value {
  font-size: 0.85rem;
  color: var(--text-muted);
}

.detail-footer {
  display: flex;
  justify-content: space-between;
  align-items: center;
  border-top: 1px solid rgba(255, 255, 255, 0.08);
  padding-top: 1.25rem;
}

.footer-right-actions {
  display: flex;
  gap: 1rem;
}

@media (max-width: 1024px) {
  .kanban-board {
    grid-template-columns: repeat(3, 1fr);
  }
}

@media (max-width: 768px) {
  .kanban-board {
    grid-template-columns: 1fr;
  }
  
  .filters-bar {
    grid-template-columns: 1fr;
  }
  
  .detail-body {
    grid-template-columns: 1fr;
  }
  
  .form-row-2 {
    grid-template-columns: 1fr;
    gap: 1.25rem;
  }
}
</style>
