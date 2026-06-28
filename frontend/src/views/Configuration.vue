<script setup>
import { ref, onMounted, computed } from 'vue';
import { api } from '../services/api';

const workspaces = ref([]);
const projects = ref([]);
const loading = ref(true);
const error = ref(null);

// Tab activa (workspaces o projects)
const activeTab = ref('workspaces');

// Estado de Formularios
const workspaceForm = ref({ id: '', nombre: '', descripcion: '' });
const isEditingWorkspace = ref(false);

const projectForm = ref({ id: '', nombre: '', tipo: 'Microservicio Back', workspaceId: '', descripcion: '' });
const isEditingProject = ref(false);

const fetchData = async () => {
  try {
    loading.value = true;
    error.value = null;
    const [wks, projs] = await Promise.all([
      api.workspaces.getAll(),
      api.projects.getAll()
    ]);
    workspaces.value = wks;
    projects.value = projs;
  } catch (err) {
    console.error(err);
    error.value = 'Error al cargar configuraciones. Verifique la API backend.';
  } finally {
    loading.value = false;
  }
};

onMounted(fetchData);

const getWorkspaceName = (id) => {
  return workspaces.value.find(w => w.id === id)?.nombre || 'N/A';
};

// --- Acciones de Workspace ---
const resetWorkspaceForm = () => {
  workspaceForm.value = { id: '', nombre: '', descripcion: '' };
  isEditingWorkspace.value = false;
};

const editWorkspace = (workspace) => {
  workspaceForm.value = { ...workspace };
  isEditingWorkspace.value = true;
};

const saveWorkspace = async () => {
  try {
    loading.value = true;
    if (isEditingWorkspace.value) {
      await api.workspaces.update(workspaceForm.value.id, workspaceForm.value);
    } else {
      await api.workspaces.create(workspaceForm.value);
    }
    resetWorkspaceForm();
    await fetchData();
  } catch (err) {
    alert('Error al guardar espacio de trabajo: ' + err.message);
  } finally {
    loading.value = false;
  }
};

const deleteWorkspace = async (id) => {
  // Verificar si hay proyectos asociados antes de borrar
  const associatedProjects = projects.value.filter(p => p.workspaceId === id);
  if (associatedProjects.length > 0) {
    alert(`No se puede eliminar. Hay ${associatedProjects.length} proyecto(s) asociados a este espacio. Elimínelos primero.`);
    return;
  }

  if (confirm('¿Está seguro de que desea eliminar este Espacio de Trabajo?')) {
    try {
      loading.value = true;
      await api.workspaces.delete(id);
      await fetchData();
    } catch (err) {
      alert('Error al eliminar espacio de trabajo: ' + err.message);
    } finally {
      loading.value = false;
    }
  }
};

// --- Acciones de Project ---
const resetProjectForm = () => {
  projectForm.value = { 
    id: '', 
    nombre: '', 
    tipo: 'Microservicio Back', 
    workspaceId: workspaces.value[0]?.id || '', 
    descripcion: '' 
  };
  isEditingProject.value = false;
};

const editProject = (project) => {
  projectForm.value = { ...project };
  isEditingProject.value = true;
};

const saveProject = async () => {
  try {
    loading.value = true;
    if (isEditingProject.value) {
      await api.projects.update(projectForm.value.id, projectForm.value);
    } else {
      await api.projects.create(projectForm.value);
    }
    resetProjectForm();
    await fetchData();
  } catch (err) {
    alert('Error al guardar proyecto/microservicio: ' + err.message);
  } finally {
    loading.value = false;
  }
};

const deleteProject = async (id) => {
  if (confirm('¿Está seguro de que desea eliminar este Proyecto/Microservicio?')) {
    try {
      loading.value = true;
      await api.projects.delete(id);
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
  <div class="config-view">
    <div class="config-header">
      <div class="title-section">
        <h1>Configuración de Negocio</h1>
        <p class="subtitle">Gestione los espacios de trabajo y los componentes tecnológicos de la empresa.</p>
      </div>
    </div>

    <!-- Navegación de Pestañas -->
    <div class="tabs-nav glass-panel">
      <button 
        @click="activeTab = 'workspaces'; resetWorkspaceForm(); resetProjectForm();" 
        class="tab-btn" 
        :class="{ active: activeTab === 'workspaces' }"
      >
        🏢 Espacios de Trabajo ({{ workspaces.length }})
      </button>
      <button 
        @click="activeTab = 'projects'; resetWorkspaceForm(); resetProjectForm();" 
        class="tab-btn" 
        :class="{ active: activeTab === 'projects' }"
      >
        🧩 Microservicios & Proyectos ({{ projects.length }})
      </button>
    </div>

    <div v-if="loading && workspaces.length === 0" class="loading-state">
      <div class="spinner"></div>
      <p>Cargando datos de configuración...</p>
    </div>

    <div v-else class="config-container">
      
      <!-- PESTAÑA: ESPACIOS DE TRABAJO -->
      <div v-if="activeTab === 'workspaces'" class="tab-content animate-fade">
        <div class="config-grid">
          
          <!-- Formulario -->
          <div class="form-section glass-panel">
            <h2>{{ isEditingWorkspace ? 'Editar Espacio' : 'Nuevo Espacio de Trabajo' }}</h2>
            <form @submit.prevent="saveWorkspace" class="input-form">
              <div class="form-group">
                <label>Nombre del Espacio de Trabajo *</label>
                <input v-model="workspaceForm.nombre" type="text" required class="input-control" placeholder="Ej: Facturación, Cobranzas">
              </div>
              
              <div class="form-group">
                <label>Descripción</label>
                <textarea v-model="workspaceForm.descripcion" rows="3" class="input-control" placeholder="Escriba la descripción o alcance de esta área..."></textarea>
              </div>

              <div class="form-actions-inline">
                <button v-if="isEditingWorkspace" type="button" @click="resetWorkspaceForm" class="btn btn-secondary btn-sm">
                  Cancelar
                </button>
                <button type="submit" class="btn btn-primary btn-sm">
                  {{ isEditingWorkspace ? 'Actualizar' : 'Crear Espacio' }}
                </button>
              </div>
            </form>
          </div>

          <!-- Listado -->
          <div class="list-section glass-panel">
            <h2>Listado de Espacios</h2>
            <div class="table-wrapper">
              <table class="config-table">
                <thead>
                  <tr>
                    <th>Nombre</th>
                    <th>Descripción</th>
                    <th style="text-align: right;">Acciones</th>
                  </tr>
                </thead>
                <tbody>
                  <tr v-for="wk in workspaces" :key="wk.id">
                    <td class="td-highlight">{{ wk.nombre }}</td>
                    <td class="td-muted">{{ wk.descripcion || 'Sin descripción' }}</td>
                    <td class="td-actions">
                      <button @click="editWorkspace(wk)" class="action-edit-btn" title="Editar">✏️</button>
                      <button @click="deleteWorkspace(wk.id)" class="action-delete-btn" title="Eliminar">🗑️</button>
                    </td>
                  </tr>
                  <tr v-if="workspaces.length === 0">
                    <td colspan="3" class="empty-table">No hay espacios de trabajo registrados.</td>
                  </tr>
                </tbody>
              </table>
            </div>
          </div>

        </div>
      </div>

      <!-- PESTAÑA: PROYECTOS / APLICACIONES -->
      <div v-if="activeTab === 'projects'" class="tab-content animate-fade">
        <div class="config-grid">
          
          <!-- Formulario -->
          <div class="form-section glass-panel">
            <h2>{{ isEditingProject ? 'Editar Componente' : 'Nuevo Componente/Proyecto' }}</h2>
            <form @submit.prevent="saveProject" class="input-form">
              <div class="form-group">
                <label>Nombre del Proyecto/Componente *</label>
                <input v-model="projectForm.nombre" type="text" required class="input-control" placeholder="Ej: API de Pagos, Portal Web de Clientes">
              </div>

              <div class="form-row-2">
                <div class="form-group">
                  <label>Tipo de Proyecto</label>
                  <select v-model="projectForm.tipo" class="input-control">
                    <option value="Microservicio Back">Microservicio Backend</option>
                    <option value="Microservicio Front">Microservicio Frontend</option>
                    <option value="Monolito">Monolito</option>
                    <option value="Base de Datos">Base de Datos / Scripts SQL</option>
                  </select>
                </div>

                <div class="form-group">
                  <label>Espacio de Trabajo *</label>
                  <select v-model="projectForm.workspaceId" required class="input-control">
                    <option value="" disabled>Seleccione Espacio</option>
                    <option v-for="wk in workspaces" :key="wk.id" :value="wk.id">{{ wk.nombre }}</option>
                  </select>
                </div>
              </div>

              <div class="form-group">
                <label>Descripción del Componente</label>
                <textarea v-model="projectForm.descripcion" rows="3" class="input-control" placeholder="Descripción breve de su arquitectura o función..."></textarea>
              </div>

              <div class="form-actions-inline">
                <button v-if="isEditingProject" type="button" @click="resetProjectForm" class="btn btn-secondary btn-sm">
                  Cancelar
                </button>
                <button type="submit" class="btn btn-primary btn-sm">
                  {{ isEditingProject ? 'Actualizar' : 'Crear Componente' }}
                </button>
              </div>
            </form>
          </div>

          <!-- Listado -->
          <div class="list-section glass-panel">
            <h2>Componentes del Ecosistema</h2>
            <div class="table-wrapper">
              <table class="config-table">
                <thead>
                  <tr>
                    <th>Nombre</th>
                    <th>Tipo</th>
                    <th>Espacio de Trabajo</th>
                    <th style="text-align: right;">Acciones</th>
                  </tr>
                </thead>
                <tbody>
                  <tr v-for="proj in projects" :key="proj.id">
                    <td class="td-highlight">{{ proj.nombre }}</td>
                    <td>
                      <span class="badge proj-type-badge">{{ proj.tipo }}</span>
                    </td>
                    <td class="td-muted">{{ getWorkspaceName(proj.workspaceId) }}</td>
                    <td class="td-actions">
                      <button @click="editProject(proj)" class="action-edit-btn" title="Editar">✏️</button>
                      <button @click="deleteProject(proj.id)" class="action-delete-btn" title="Eliminar">🗑️</button>
                    </td>
                  </tr>
                  <tr v-if="projects.length === 0">
                    <td colspan="4" class="empty-table">No hay proyectos o microservicios registrados.</td>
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
.config-view {
  display: flex;
  flex-direction: column;
  gap: 1.5rem;
}

.config-header {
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

/* Pestañas */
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

/* Grid de Configuración */
.config-grid {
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

.form-row-2 {
  display: grid;
  grid-template-columns: 1fr 1fr;
  gap: 1rem;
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

.td-muted {
  font-size: 0.8rem;
  color: var(--text-dim);
}

.proj-type-badge {
  background: rgba(139, 92, 246, 0.1);
  color: hsl(250, 95%, 75%);
  border: 1px solid rgba(139, 92, 246, 0.15);
  padding: 0.15rem 0.4rem;
  font-size: 0.7rem;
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
  .config-grid {
    grid-template-columns: 1fr;
  }
}
</style>
