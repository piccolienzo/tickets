<script setup>
import { ref, onMounted, computed } from 'vue';
import { api } from '../services/api';

const developers = ref([]);
const tickets = ref([]);
const projects = ref([]);
const workspaces = ref([]);
const analysts = ref([]);
const loading = ref(true);
const error = ref(null);

const fetchData = async () => {
  try {
    loading.value = true;
    error.value = null;
    
    const [devsRes, tixRes, projsRes, wkRes, ansRes] = await Promise.all([
      api.developers.getAll(),
      api.tickets.getAll(),
      api.projects.getAll(),
      api.workspaces.getAll(),
      api.analysts.getAll()
    ]);

    developers.value = devsRes;
    tickets.value = tixRes;
    projects.value = projsRes;
    workspaces.value = wkRes;
    analysts.value = ansRes;
  } catch (err) {
    console.error('Error fetching dashboard data:', err);
    error.value = 'No se pudieron cargar los datos del Dashboard. Verifique que el backend esté ejecutándose.';
  } finally {
    loading.value = false;
  }
};

onMounted(() => {
  fetchData();
  // Actualizar automáticamente cada 15 segundos para mantener visibilidad de los devs
  const interval = setInterval(fetchData, 15000);
  return () => clearInterval(interval);
});

// Relación de Datos
const getTicketById = (id) => tickets.value.find(t => t.id === id);
const getProjectById = (id) => projects.value.find(p => p.id === id);
const getWorkspaceById = (id) => workspaces.value.find(w => w.id === id);
const getAnalystById = (id) => analysts.value.find(a => a.id === id);

// Desarrolladores con su detalle de ticket activo
const developerActiveTasks = computed(() => {
  return developers.value.map(dev => {
    const activeTicket = dev.currentTicketId ? getTicketById(dev.currentTicketId) : null;
    let project = null;
    let workspace = null;
    let analyst = null;

    if (activeTicket) {
      project = getProjectById(activeTicket.projectId);
      workspace = getWorkspaceById(activeTicket.workspaceId);
      analyst = getAnalystById(activeTicket.analystId);
    }

    return {
      ...dev,
      activeTicket,
      project,
      workspace,
      analyst
    };
  });
});

// Estadísticas
const stats = computed(() => {
  const totalDevs = developers.value.length;
  const devsWorking = developers.value.filter(d => d.currentTicketId).length;
  const activeTix = tickets.value.filter(t => t.estado === 'InProgress').length;
  const criticalTix = tickets.value.filter(t => t.estado === 'InProgress' && t.prioridad === 'Critica').length;

  return {
    totalDevs,
    devsWorking,
    devsIdle: totalDevs - devsWorking,
    activeTix,
    criticalTix
  };
});

// Obtener iniciales para el avatar
const getInitials = (name) => {
  if (!name) return '??';
  const parts = name.split(' ');
  if (parts.length > 1) {
    return (parts[0][0] + parts[1][0]).toUpperCase();
  }
  return parts[0].substring(0, 2).toUpperCase();
};

// Obtener color degradado para el avatar del desarrollador
const getAvatarGradient = (id) => {
  const colors = [
    'linear-gradient(135deg, #a855f7 0%, #6366f1 100%)', // Morado a Índigo
    'linear-gradient(135deg, #06b6d4 0%, #3b82f6 100%)', // Cyan a Azul
    'linear-gradient(135deg, #f97316 0%, #e11d48 100%)', // Naranja a Rosa
    'linear-gradient(135deg, #10b981 0%, #059669 100%)', // Esmeralda
    'linear-gradient(135deg, #ec4899 0%, #8b5cf6 100%)'  // Rosa a Violeta
  ];
  if (!id) return colors[0];
  const charCodeSum = id.split('').reduce((acc, char) => acc + char.charCodeAt(0), 0);
  return colors[charCodeSum % colors.length];
};
</script>

<template>
  <div class="dashboard-view">
    <div class="dashboard-header">
      <div class="title-section">
        <h1>Dashboard General</h1>
        <p class="subtitle">Estado de trabajo activo y control de requerimientos en tiempo real.</p>
      </div>
      <button @click="fetchData" class="btn btn-secondary">
        <span>🔄</span> Actualizar
      </button>
    </div>

    <!-- Mensaje de Error -->
    <div v-if="error" class="error-panel glass-panel">
      <div class="error-icon">⚠️</div>
      <div class="error-content">
        <h3>Error de Conexión</h3>
        <p>{{ error }}</p>
        <button @click="fetchData" class="btn btn-primary" style="margin-top: 1rem;">Intentar Nuevamente</button>
      </div>
    </div>

    <div v-else-if="loading" class="loading-state">
      <div class="spinner"></div>
      <p>Cargando información del equipo...</p>
    </div>

    <div v-else>
      <!-- Panel de Estadísticas -->
      <section class="stats-grid">
        <div class="stat-card glass-panel">
          <div class="stat-icon">👥</div>
          <div class="stat-info">
            <span class="stat-label">Desarrolladores Activos</span>
            <span class="stat-value">{{ stats.devsWorking }}<span class="stat-total">/{{ stats.totalDevs }}</span></span>
          </div>
        </div>

        <div class="stat-card glass-panel">
          <div class="stat-icon">🎯</div>
          <div class="stat-info">
            <span class="stat-label">Tickets En Progreso</span>
            <span class="stat-value">{{ stats.activeTix }}</span>
          </div>
        </div>

        <div class="stat-card glass-panel" :class="{ 'glow-critical': stats.criticalTix > 0 }">
          <div class="stat-icon danger-icon">🚨</div>
          <div class="stat-info">
            <span class="stat-label">Tareas Críticas Activas</span>
            <span class="stat-value text-critical">{{ stats.criticalTix }}</span>
          </div>
        </div>

        <div class="stat-card glass-panel">
          <div class="stat-icon idle-icon">💤</div>
          <div class="stat-info">
            <span class="stat-label">Desarrolladores Disponibles</span>
            <span class="stat-value">{{ stats.devsIdle }}</span>
          </div>
        </div>
      </section>

      <!-- Grid de Desarrolladores -->
      <section class="section-container">
        <h2 class="section-title">¿En qué está trabajando el equipo ahora mismo?</h2>
        
        <div class="devs-grid">
          <div 
            v-for="dev in developerActiveTasks" 
            :key="dev.id" 
            class="dev-card glass-panel"
            :class="{ 
              'active-card': dev.activeTicket,
              'glow-critical': dev.activeTicket && dev.activeTicket.prioridad === 'Critica',
              'glow-high': dev.activeTicket && dev.activeTicket.prioridad === 'Alta'
            }"
          >
            <div class="dev-card-header">
              <div class="avatar" :style="{ background: getAvatarGradient(dev.id) }">
                {{ getInitials(dev.nombre) }}
              </div>
              <div class="dev-identity">
                <h3>{{ dev.nombre }}</h3>
                <span class="dev-email">{{ dev.email }}</span>
              </div>
              <div class="status-indicator">
                <span v-if="dev.activeTicket" class="dot-pulse green-dot"></span>
                <span v-else class="dot grey-dot"></span>
                <span class="status-text">{{ dev.activeTicket ? 'Trabajando' : 'Disponible' }}</span>
              </div>
            </div>

            <div class="dev-card-body">
              <!-- Si está trabajando en un ticket -->
              <div v-if="dev.activeTicket" class="active-ticket-info animate-fade">
                <div class="ticket-header-group">
                  <span class="badge priority-badge" :class="'priority-' + dev.activeTicket.prioridad.toLowerCase()">
                    {{ dev.activeTicket.prioridad }}
                  </span>
                  <span class="badge type-badge">
                    {{ dev.activeTicket.tipo }}
                  </span>
                </div>
                
                <h4 class="ticket-title">{{ dev.activeTicket.titulo }}</h4>
                
                <div class="meta-row">
                  <span class="meta-icon">🏢</span>
                  <div class="meta-details">
                    <span class="meta-label">Espacio:</span>
                    <span class="meta-value">{{ dev.workspace ? dev.workspace.nombre : 'N/A' }}</span>
                  </div>
                </div>

                <div class="meta-row">
                  <span class="meta-icon">🧩</span>
                  <div class="meta-details">
                    <span class="meta-label">Proyecto:</span>
                    <span class="meta-value font-highlight">{{ dev.project ? dev.project.nombre : 'N/A' }}</span>
                  </div>
                </div>

                <div v-if="dev.analyst" class="meta-row">
                  <span class="meta-icon">👤</span>
                  <div class="meta-details">
                    <span class="meta-label">Analista Funcional:</span>
                    <span class="meta-value">{{ dev.analyst.nombre }}</span>
                  </div>
                </div>

                <!-- Indicador visual de tipo de tarea DB/SQL -->
                <div v-if="dev.activeTicket.notasSql" class="sql-banner">
                  <span class="sql-icon">💾</span> Requiere ejecución de Scripts SQL
                </div>
              </div>

              <!-- Si está libre -->
              <div v-else class="idle-info">
                <p>Sin tareas activas asignadas actualmente.</p>
                <router-link to="/kanban" class="btn btn-secondary btn-sm">Asignar Ticket</router-link>
              </div>
            </div>
          </div>
        </div>
      </section>
    </div>
  </div>
</template>

<style scoped>
.dashboard-view {
  display: flex;
  flex-direction: column;
  gap: 2rem;
}

.dashboard-header {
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

/* Error Panel */
.error-panel {
  display: flex;
  align-items: flex-start;
  gap: 1.5rem;
  padding: 2rem;
  border-color: rgba(239, 68, 68, 0.2);
  background: rgba(239, 68, 68, 0.05);
}

.error-icon {
  font-size: 2.5rem;
}

.error-content h3 {
  color: hsl(0, 85%, 65%);
  margin-bottom: 0.5rem;
}

.error-content p {
  color: var(--text-muted);
}

/* Loading State */
.loading-state {
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  padding: 4rem;
  gap: 1.5rem;
  color: var(--text-muted);
}

.spinner {
  width: 40px;
  height: 40px;
  border: 4px solid rgba(255, 255, 255, 0.1);
  border-left-color: var(--primary);
  border-radius: 50%;
  animation: spin 1s linear infinite;
}

@keyframes spin {
  0% { transform: rotate(0deg); }
  100% { transform: rotate(360deg); }
}

/* Stats Grid */
.stats-grid {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(240px, 1fr));
  gap: 1.5rem;
}

.stat-card {
  display: flex;
  align-items: center;
  gap: 1.25rem;
  padding: 1.5rem;
}

.stat-icon {
  font-size: 2.2rem;
  background: rgba(255, 255, 255, 0.04);
  width: 60px;
  height: 60px;
  display: flex;
  align-items: center;
  justify-content: center;
  border-radius: 12px;
  border: 1px solid rgba(255, 255, 255, 0.05);
}

.danger-icon {
  background: rgba(239, 68, 68, 0.1);
}

.idle-icon {
  background: rgba(100, 116, 139, 0.1);
}

.stat-info {
  display: flex;
  flex-direction: column;
}

.stat-label {
  font-size: 0.85rem;
  color: var(--text-muted);
}

.stat-value {
  font-size: 1.8rem;
  font-weight: 700;
  font-family: var(--font-heading);
}

.stat-total {
  font-size: 1rem;
  color: var(--text-dim);
}

.text-critical {
  color: hsl(0, 85%, 60%);
  text-shadow: 0 0 10px rgba(239, 68, 68, 0.2);
}

/* Grid de Desarrolladores */
.section-container {
  margin-top: 1rem;
}

.section-title {
  font-size: 1.5rem;
  font-weight: 600;
  margin-bottom: 1.5rem;
  color: var(--text-main);
}

.devs-grid {
  display: grid;
  grid-template-columns: repeat(auto-fill, minmax(340px, 1fr));
  gap: 1.5rem;
}

.dev-card {
  padding: 1.5rem;
  display: flex;
  flex-direction: column;
  gap: 1.2rem;
  background: rgba(15, 23, 42, 0.4);
}

.dev-card.active-card {
  background: rgba(15, 23, 42, 0.65);
  border-color: rgba(99, 102, 241, 0.2);
}

/* Glow effects */
.dev-card.glow-critical {
  border-color: rgba(239, 68, 68, 0.35);
  box-shadow: 0 8px 30px rgba(239, 68, 68, 0.08);
}

.dev-card.glow-high {
  border-color: rgba(249, 115, 22, 0.35);
  box-shadow: 0 8px 30px rgba(249, 115, 22, 0.08);
}

.dev-card-header {
  display: flex;
  align-items: center;
  gap: 0.75rem;
  border-bottom: 1px solid rgba(255, 255, 255, 0.05);
  padding-bottom: 0.8rem;
}

.avatar {
  width: 48px;
  height: 48px;
  border-radius: 50%;
  display: flex;
  align-items: center;
  justify-content: center;
  font-family: var(--font-heading);
  font-weight: 700;
  font-size: 1.1rem;
  color: #fff;
  border: 1px solid rgba(255, 255, 255, 0.2);
}

.dev-identity {
  display: flex;
  flex-direction: column;
  flex: 1;
}

.dev-identity h3 {
  font-size: 1.05rem;
  font-weight: 600;
}

.dev-email {
  font-size: 0.75rem;
  color: var(--text-dim);
}

.status-indicator {
  display: flex;
  align-items: center;
  gap: 0.4rem;
  background: rgba(255, 255, 255, 0.04);
  padding: 0.3rem 0.6rem;
  border-radius: 20px;
  border: 1px solid rgba(255, 255, 255, 0.05);
}

.status-text {
  font-size: 0.7rem;
  font-weight: 500;
  color: var(--text-muted);
}

.dot {
  width: 6px;
  height: 6px;
  border-radius: 50%;
  display: inline-block;
}

.dot-pulse {
  width: 6px;
  height: 6px;
  border-radius: 50%;
  display: inline-block;
  position: relative;
}

.green-dot {
  background-color: #22c55e;
}

.green-dot::after {
  content: '';
  position: absolute;
  top: 0;
  left: 0;
  width: 100%;
  height: 100%;
  background-color: #22c55e;
  border-radius: 50%;
  animation: pulse-ring 1.5s cubic-bezier(0.455, 0.03, 0.515, 0.955) infinite;
}

@keyframes pulse-ring {
  0% { transform: scale(0.8); opacity: 0.5; }
  100% { transform: scale(2.4); opacity: 0; }
}

.grey-dot {
  background-color: #64748b;
}

/* Active Ticket Details */
.active-ticket-info {
  display: flex;
  flex-direction: column;
  gap: 0.75rem;
}

.ticket-header-group {
  display: flex;
  gap: 0.5rem;
}

.priority-badge {
  font-size: 0.65rem;
}

.priority-critica {
  background: rgba(239, 68, 68, 0.15);
  color: #f87171;
  border: 1px solid rgba(239, 68, 68, 0.2);
}

.priority-alta {
  background: rgba(249, 115, 22, 0.15);
  color: #fb923c;
  border: 1px solid rgba(249, 115, 22, 0.2);
}

.priority-media {
  background: rgba(59, 130, 246, 0.15);
  color: #60a5fa;
  border: 1px solid rgba(59, 130, 246, 0.2);
}

.priority-baja {
  background: rgba(100, 116, 139, 0.15);
  color: #94a3b8;
  border: 1px solid rgba(100, 116, 139, 0.2);
}

.type-badge {
  background: rgba(255, 255, 255, 0.06);
  color: var(--text-muted);
  border: 1px solid rgba(255, 255, 255, 0.08);
  font-size: 0.65rem;
}

.ticket-title {
  font-size: 1.05rem;
  font-weight: 600;
  line-height: 1.35;
  color: #fff;
}

.meta-row {
  display: flex;
  align-items: center;
  gap: 0.6rem;
}

.meta-icon {
  font-size: 0.95rem;
  opacity: 0.8;
}

.meta-details {
  display: flex;
  gap: 0.4rem;
  font-size: 0.8rem;
}

.meta-label {
  color: var(--text-dim);
}

.meta-value {
  color: var(--text-muted);
}

.font-highlight {
  color: var(--text-main);
  font-weight: 500;
}

.sql-banner {
  margin-top: 0.5rem;
  background: rgba(6, 182, 212, 0.08);
  border: 1px solid rgba(6, 182, 212, 0.15);
  border-radius: 8px;
  padding: 0.4rem 0.8rem;
  font-size: 0.75rem;
  color: var(--accent-cyan);
  display: flex;
  align-items: center;
  gap: 0.4rem;
}

/* Idle layout */
.idle-info {
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  padding: 1.5rem 0.5rem;
  border: 1px dashed rgba(255, 255, 255, 0.1);
  border-radius: 10px;
  text-align: center;
  gap: 0.8rem;
}

.idle-info p {
  color: var(--text-dim);
  font-size: 0.85rem;
}

.btn-sm {
  font-size: 0.75rem;
  padding: 0.4rem 0.8rem;
  border-radius: 6px;
}

@media (max-width: 480px) {
  .devs-grid {
    grid-template-columns: 1fr;
  }
}
</style>
