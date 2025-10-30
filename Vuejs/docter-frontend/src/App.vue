<template>
  <div>
    <!-- Navbar -->
    <nav class="navbar navbar-expand-lg navbar-dark hospital-navbar shadow sticky-top">
      <div class="container-fluid">
        <!-- Brand -->
        <router-link
          class="navbar-brand d-flex align-items-center fw-bold text-white"
          to="/home"
        >
          <span class="fs-4">🏥 Hospital Management</span>
        </router-link>

        <!-- Mobile Toggle -->
        <button
          class="navbar-toggler"
          type="button"
          data-bs-toggle="collapse"
          data-bs-target="#navbarNav"
          aria-controls="navbarNav"
          aria-expanded="false"
          aria-label="Toggle navigation"
        >
          <span class="navbar-toggler-icon"></span>
        </button>

        <!-- Nav Links -->
        <div class="collapse navbar-collapse" id="navbarNav">
          <ul class="navbar-nav ms-auto align-items-lg-center">
            <li class="nav-item">
              <router-link class="nav-link px-3" to="/home" active-class="active">🏠 Home</router-link>
            </li>
            <li class="nav-item">
              <router-link class="nav-link px-3" to="/PatientList" active-class="active">🧑‍🤝‍🧑 Patients</router-link>
            </li>
            <li class="nav-item">
              <router-link class="nav-link px-3" to="/appoinment" active-class="active">📅 Appointments</router-link>
            </li>
            <li class="nav-item">
              <router-link class="nav-link px-3" to="/docter" active-class="active">👨‍⚕️ Doctors</router-link>
            </li>
            <li class="nav-item">
              <router-link class="nav-link px-3" to="/room" active-class="active">🏨 Rooms</router-link>
            </li>
          </ul>

          <!-- Right Side (User Info / Logout) -->
          <ul class="navbar-nav ms-3 align-items-lg-center">
            <li class="nav-item">
              <span class="nav-link text-white fw-semibold">👤 Admin</span>
            </li>
            <li class="nav-item">
              <button class="btn btn-sm btn-outline-light ms-2">Logout</button>
            </li>
          </ul>
        </div>
      </div>
    </nav>

    <!-- Main Content -->
    <main class="container py-4">
      <RouterView />
    </main>
  </div>
</template>

<script setup>
</script>

<style scoped>
/* Navbar Hospital Theme */
.hospital-navbar {
  background: linear-gradient(90deg, #0077b6, #0096c7); /* Blue healthcare palette */
}

/* Active Menu */
.nav-link.active {
  font-weight: 600;
  color: #ffffff !important;
  background-color: rgba(255, 255, 255, 0.25);
  border-radius: 8px;
  transition: 0.3s ease-in-out;
}

/* Hover Effect */
.nav-link:hover {
  color: #e0f7fa !important;
  background-color: rgba(255, 255, 255, 0.15);
  border-radius: 8px;
  transition: 0.3s ease-in-out;
}

/* Logout Button */
button.btn-outline-light {
  font-weight: 500;
  border-radius: 20px;
  padding: 6px 16px;
  transition: 0.3s ease-in-out;
}

button.btn-outline-light:hover {
  background-color: #ffffff;
  color: #0077b6;
}
</style>
