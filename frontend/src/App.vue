<template>
  <div class="app-container">
    <header class="navbar-header glass-panel">
      <div class="navbar-logo">
        <span class="logo-symbol">⚡</span>
        <span class="logo-text">DevControl</span>
      </div>
      <nav class="navbar-links">
        <router-link to="/" class="nav-item" active-class="active">
          <span class="nav-icon">📊</span> Dashboard
        </router-link>
        <router-link to="/kanban" class="nav-item" active-class="active">
          <span class="nav-icon">📋</span> Kanban
        </router-link>
        <router-link to="/configuration" class="nav-item" active-class="active">
          <span class="nav-icon">⚙️</span> Proyectos
        </router-link>
        <router-link to="/team" class="nav-item" active-class="active">
          <span class="nav-icon">👥</span> Equipo
        </router-link>
      </nav>
    </header>

    <main class="app-main-content">
      <router-view v-slot="{ Component }">
        <transition name="fade" mode="out-in">
          <component :is="Component" />
        </transition>
      </router-view>
    </main>

    <footer class="app-footer">
      <p>© 2026 DevControl - Sistema de Control e Imputación de Requerimientos</p>
    </footer>
  </div>
</template>

<style scoped>
.app-container {
  display: flex;
  flex-direction: column;
  min-height: 100vh;
  padding: 1.5rem;
  max-width: 1400px;
  margin: 0 auto;
}

.navbar-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  padding: 1rem 2rem;
  margin-bottom: 2rem;
  border-radius: 16px;
}

.navbar-logo {
  display: flex;
  align-items: center;
  gap: 0.5rem;
}

.logo-symbol {
  font-size: 1.6rem;
  filter: drop-shadow(0 0 8px var(--primary));
}

.logo-text {
  font-family: var(--font-heading);
  font-weight: 800;
  font-size: 1.4rem;
  background: linear-gradient(135deg, #fff 0%, var(--primary) 100%);
  -webkit-background-clip: text;
  -webkit-text-fill-color: transparent;
  letter-spacing: -0.03em;
}

.navbar-links {
  display: flex;
  gap: 1.5rem;
}

.nav-item {
  color: var(--text-muted);
  text-decoration: none;
  font-family: var(--font-heading);
  font-size: 0.95rem;
  font-weight: 500;
  display: flex;
  align-items: center;
  gap: 0.4rem;
  padding: 0.5rem 1rem;
  border-radius: 8px;
  transition: all 0.25s ease;
}

.nav-item:hover {
  color: var(--text-main);
  background: rgba(255, 255, 255, 0.05);
}

.nav-item.active {
  color: #fff;
  background: rgba(139, 92, 246, 0.15);
  box-shadow: inset 0 0 12px rgba(139, 92, 246, 0.1), 0 0 2px rgba(139, 92, 246, 0.2);
  border-left: 2px solid var(--primary);
}

.app-main-content {
  flex: 1;
}

.app-footer {
  text-align: center;
  padding: 2rem 0;
  color: var(--text-dim);
  font-size: 0.8rem;
}

@media (max-width: 768px) {
  .navbar-header {
    flex-direction: column;
    gap: 1rem;
    padding: 1.2rem;
  }
  
  .navbar-links {
    width: 100%;
    justify-content: space-around;
    gap: 0.5rem;
  }
  
  .nav-item {
    font-size: 0.85rem;
    padding: 0.4rem 0.6rem;
  }
}
</style>
