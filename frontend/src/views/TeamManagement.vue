<script setup>
import { ref, onMounted, computed } from 'vue';
import { api } from '../services/api';

const developers = ref([]);
const analysts = ref([]);
const tickets = ref([]);
const loading = ref(true);
const error = ref(null);

// Tab activa (developers o analysts)
const activeTab = ref('developers');

// Estado de Formularios
const developerForm = ref({ id: '', nombre: '', email: '' });
const isEditingDev = ref(false);

const analystForm = ref({ id: '', nombre: '', email: '' });
const isEditingAnalyst = ref(false);

const fetchData = async () => {
  try {
    loading.value = true;
    error.value = null;
    const [devs, ans, tix] = await Promise.all([
      api.developers.getAll(),
      api.analysts.getAll(),
      api.tickets.getAll()
    ]);
    developers.value = devs;
    analysts.value = ans;
    tickets.value = tix;
  } catch (err) {
    console.error(err);
    error.value = 'No se pudieron cargar los datos del equipo. Verifique que la API esté encendida.';
  } finally {
    loading.value = false;
  }
};

onMounted(fetchData);

// Obtener título del ticket activo del desarrollador
const getActiveTicketTitle = (ticketId) => {
  if (!ticketId) return 'Disponible / Sin tarea activa';
  const ticket = tickets.value.find(t => t.id === ticketId);
  return ticket ? ticket.titulo : 'Ticket no encontrado';
};

// --- Acciones Desarrollador ---
const resetDevForm = () => {
  developerForm.value = { id: '', nombre: '', email: '' };
  isEditingDev.value = false;
};

const editDev = (dev) => {
  developerForm.value = { ...dev };
  isEditingDev.value = true;
};

const saveDev = async () => {
  try {
    loading.value = true;
    if (isEditingDev.value) {
      await api.developers.update(developerForm.value.id, developerForm.value);
    } else {
      await api.developers.create(developerForm.value);
    }
    resetDevForm();
    await fetchData();
  } catch (err) {
    alert('Error al guardar desarrollador: ' + err.message);
  } finally {
    loading.value = false;
  }
};

const deleteDev = async (id) => {
  // Verificar si tiene ticket asignado
  const dev = developers.value.find(d => d.id === id);
  if (dev && dev.currentTicketId) {
    alert('No se puede eliminar un desarrollador con un ticket activo en progreso. Cambie de estado o desasigne el ticket primero.');
    return;
  }

  if (confirm('¿Está seguro de que desea eliminar a este desarrollador?')) {
    try {
      loading.value = true;
      await api.developers.delete(id);
      await fetchData();
    } catch (err) {
      alert('Error al eliminar: ' + err.message);
    } finally {
      loading.value = false;
    }
  }
};

// --- Acciones Analista ---
const resetAnalystForm = () => {
  analystForm.value = { id: '', nombre: '', email: '' };
  isEditingAnalyst.value = false;
};

const editAnalyst = (analyst) => {
  analystForm.value = { ...analyst };
  isEditingAnalyst.value = true;
};

const saveAnalyst = async () => {
  try {
    loading.value = true;
    if (isEditingAnalyst.value) {
      await api.analysts.update(analystForm.value.id, analystForm.value);
    } else {
      await api.analysts.create(analystForm.value);
    }
    resetAnalystForm();
    await fetchData();
  } catch (err) {
    alert('Error al guardar analista: ' + err.message);
  } finally {
    loading.value = false;
  }
};

const deleteAnalyst = async (id) => {
  // Verificar si hay tickets que dependan de este analista
  const associatedTickets = tickets.value.filter(t => t.analystId === id);
  if (associatedTickets.length > 0) {
    alert(`No se puede eliminar. Este analista sigue de cerca ${associatedTickets.length} ticket(s). Reasigne esos tickets a otro analista primero.`);
    return;
  }

  if (confirm('¿Está seguro de que desea eliminar a este analista funcional?')) {
    try {
      loading.value = true;
      await api.analysts.delete(id);
      await fetchData();
    } catch (err) {
      alert('Error al eliminar: ' + err.message);
    } finally {
      loading.value = false;
    }
  }
};
</script>

<template>
  <div class="team-view">
    <div class="team-header">
      <div class="title-section">
        <h1>Gestión del Equipo</h1>
        <p class="subtitle">Administre los roles del equipo de desarrollo y analistas de requerimientos.</p>
      </div>
    </div>

    <!-- Pestañas de Roles -->
    <div class="tabs-nav glass-panel">
      <button 
        @click="activeTab = 'developers'; resetDevForm(); resetAnalystForm();" 
        class="tab-btn" 
        :class="{ active: activeTab === 'developers' }"
      >
        💻 Desarrolladores ({{ developers.length }})
      </button>
      <button 
        @click="activeTab = 'analysts'; resetDevForm(); resetAnalystForm();" 
        class="tab-btn" 
        :class="{ active: activeTab === 'analysts' }"
      >
        👤 Analistas Funcionales ({{ analysts.length }})
      </button>
    </div>

    <div v-if="loading && developers.length === 0" class="loading-state">
      <div class="spinner"></div>
      <p>Cargando datos del equipo...</p>
    </div>

    <div v-else class="team-container">
      
      <!-- PESTAÑA: DESARROLLADORES -->
      <div v-if="activeTab === 'developers'" class="tab-content animate-fade">
        <div class="team-grid">
          
          <!-- Formulario -->
          <div class="form-section glass-panel">
            <h2>{{ isEditingDev ? 'Editar Desarrollador' : 'Nuevo Desarrollador' }}</h2>
            <form @submit.prevent="saveDev" class="input-form">
              <div class="form-group">
                <label>Nombre Completo *</label>
                <input v-model="developerForm.nombre" type="text" required class="input-control" placeholder="Ej: Juan Pérez">
              </div>

              <div class="form-group">
                <label>Email Corporativo *</label>
                <input v-model="developerForm.email" type="email" required class="input-control" placeholder="Ej: juan.perez@empresa.com">
              </div>

              <div class="form-actions-inline">
                <button v-if="isEditingDev" type="button" @click="resetDevForm" class="btn btn-secondary btn-sm">
                  Cancelar
                </button>
                <button type="submit" class="btn btn-primary btn-sm">
                  {{ isEditingDev ? 'Actualizar' : 'Crear Registro' }}
                </button>
              </div>
            </form>
          </div>

          <!-- Listado -->
          <div class="list-section glass-panel">
            <h2>Listado de Desarrolladores</h2>
            <div class="table-wrapper">
              <table class="config-table">
                <thead>
                  <tr>
                    <th>Nombre</th>
                    <th>Email</th>
                    <th>Estado de Carga</th>
                    <th style="text-align: right;">Acciones</th>
                  </tr>
                </thead>
                <tbody>
                  <tr v-for="dev in developers" :key="dev.id">
                    <td class="td-highlight">👤 {{ dev.nombre }}</td>
                    <td>{{ dev.email }}</td>
                    <td>
                      <span 
                        class="badge status-badge"
                        :class="dev.currentTicketId ? 'work-active' : 'work-idle'"
                      >
                        {{ dev.currentTicketId ? 'Ocupado' : 'Disponible' }}
                      </span>
                      <div class="active-task-snippet" :title="getActiveTicketTitle(dev.currentTicketId)">
                        {{ getActiveTicketTitle(dev.currentTicketId) }}
                      </div>
                    </td>
                    <td class="td-actions">
                      <button @click="editDev(dev)" class="action-edit-btn" title="Editar">✏️</button>
                      <button @click="deleteDev(dev.id)" class="action-delete-btn" title="Eliminar">🗑️</button>
                    </td>
                  </tr>
                  <tr v-if="developers.length === 0">
                    <td colspan="4" class="empty-table">No hay desarrolladores registrados.</td>
                  </tr>
                </tbody>
              </table>
            </div>
          </div>

        </div>
      </div>

      <!-- PESTAÑA: ANALISTAS FUNCIONALES -->
      <div v-if="activeTab === 'analysts'" class="tab-content animate-fade">
        <div class="team-grid">
          
          <!-- Formulario -->
          <div class="form-section glass-panel">
            <h2>{{ isEditingAnalyst ? 'Editar Analista' : 'Nuevo Analista Funcional' }}</h2>
            <form @submit.prevent="saveAnalyst" class="input-form">
              <div class="form-group">
                <label>Nombre Completo *</label>
                <input v-model="analystForm.nombre" type="text" required class="input-control" placeholder="Ej: Ana Martínez">
              </div>

              <div class="form-group">
                <label>Email Corporativo *</label>
                <input v-model="analystForm.email" type="email" required class="input-control" placeholder="Ej: ana.martinez@empresa.com">
              </div>

              <div class="form-actions-inline">
                <button v-if="isEditingAnalyst" type="button" @click="resetAnalystForm" class="btn btn-secondary btn-sm">
                  Cancelar
                </button>
                <button type="submit" class="btn btn-primary btn-sm">
                  {{ isEditingAnalyst ? 'Actualizar' : 'Crear Registro' }}
                </button>
              </div>
            </form>
          </div>

          <!-- Listado -->
          <div class="list-section glass-panel">
            <h2>Listado de Analistas</h2>
            <div class="table-wrapper">
              <table class="config-table">
                <thead>
                  <tr>
                    <th>Nombre</th>
                    <th>Email</th>
                    <th style="text-align: right;">Acciones</th>
                  </tr>
                </thead>
                <tbody>
                  <tr v-for="an in analysts" :key="an.id">
                    <td class="td-highlight">👤 {{ an.nombre }}</td>
                    <td>{{ an.email }}</td>
                    <td class="td-actions">
                      <button @click="editAnalyst(an)" class="action-edit-btn" title="Editar">✏️</button>
                      <button @click="deleteAnalyst(an.id)" class="action-delete-btn" title="Eliminar">🗑️</button>
                    </td>
                  </tr>
                  <tr v-if="analysts.length === 0">
                    <td colspan="3" class="empty-table">No hay analistas funcionales registrados.</td>
                  </tr>
                </tbody>
              </table>
            </div>
          </div>

        </div>
      </div>

    </div>
  </div>
</template>

<style scoped>
.team-view {
  display: flex;
  flex-direction: column;
  gap: 1.5rem;
}

.team-header {
  margin-bottom: 0.5rem;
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

/* Tabs */
.tabs-nav {
  display: flex;
  gap: 1rem;
  padding: 0.5rem;
  border-radius: 12px;
}

.tab-btn {
  background: none;
  border: none;
  font-family: var(--font-heading);
  font-weight: 600;
  font-size: 0.95rem;
  color: var(--text-muted);
  padding: 0.75rem 1.5rem;
  border-radius: 8px;
  cursor: pointer;
  display: flex;
  align-items: center;
  gap: 0.5rem;
  transition: all 0.2s ease;
}

.tab-btn:hover {
  color: var(--text-main);
  background: rgba(255, 255, 255, 0.03);
}

.tab-btn.active {
  color: #fff;
  background: rgba(139, 92, 246, 0.15);
  box-shadow: inset 0 0 10px rgba(139, 92, 246, 0.1);
}

/* Grid */
.team-grid {
  display: grid;
  grid-template-columns: 1fr 1.5fr;
  gap: 1.5rem;
  align-items: start;
}

.form-section, .list-section {
  padding: 1.5rem;
}

.form-section h2, .list-section h2 {
  font-size: 1.25rem;
  margin-bottom: 1.25rem;
  color: var(--text-main);
  border-bottom: 1px solid rgba(255, 255, 255, 0.05);
  padding-bottom: 0.5rem;
}

.input-form {
  display: flex;
  flex-direction: column;
  gap: 1.2rem;
}

.form-group {
  display: flex;
  flex-direction: column;
  gap: 0.4rem;
}

.form-group label {
  font-size: 0.8rem;
  color: var(--text-muted);
}

.form-actions-inline {
  display: flex;
  justify-content: flex-end;
  gap: 0.75rem;
  margin-top: 0.5rem;
}

/* Tabla */
.table-wrapper {
  overflow-x: auto;
}

.config-table {
  width: 100%;
  border-collapse: collapse;
  text-align: left;
  font-size: 0.9rem;
}

.config-table th {
  padding: 0.75rem 1rem;
  color: var(--text-dim);
  font-weight: 500;
  border-bottom: 1px solid rgba(255, 255, 255, 0.08);
}

.config-table td {
  padding: 0.85rem 1rem;
  border-bottom: 1px solid rgba(255, 255, 255, 0.04);
  color: var(--text-muted);
  vertical-align: middle;
}

.td-highlight {
  color: var(--text-main);
  font-weight: 500;
}

.status-badge {
  font-size: 0.65rem;
  padding: 0.15rem 0.4rem;
}

.work-active {
  background: rgba(239, 68, 68, 0.15);
  color: #f87171;
  border: 1px solid rgba(239, 68, 68, 0.2);
}

.work-idle {
  background: rgba(34, 197, 94, 0.15);
  color: #4ade80;
  border: 1px solid rgba(34, 197, 94, 0.2);
}

.active-task-snippet {
  font-size: 0.75rem;
  color: var(--text-dim);
  margin-top: 0.25rem;
  max-width: 220px;
  overflow: hidden;
  text-overflow: ellipsis;
  white-space: nowrap;
}

.td-actions {
  text-align: right;
  white-space: nowrap;
}

.action-edit-btn, .action-delete-btn {
  background: none;
  border: none;
  font-size: 1rem;
  cursor: pointer;
  padding: 0.25rem;
  margin-left: 0.5rem;
  border-radius: 4px;
  transition: background 0.15s ease;
}

.action-edit-btn:hover {
  background: rgba(255, 255, 255, 0.05);
}

.action-delete-btn:hover {
  background: rgba(239, 68, 68, 0.1);
}

.empty-table {
  text-align: center;
  padding: 3rem 1rem;
  color: var(--text-dim);
}

@media (max-width: 900px) {
  .team-grid {
    grid-template-columns: 1fr;
  }
}
</style>
