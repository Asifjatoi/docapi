<template>
  <div class="container mt-4">
    <h2 class="text-success mb-3">Appointment Management</h2>

    <!-- Add / Update Appointment Form -->
    <div class="card p-3 mb-4">
      <h4 class="text-primary">
        {{ editMode ? "Update Appointment" : "Add New Appointment" }}
      </h4>
      <form @submit.prevent="handleSubmit">
        <div class="mb-2">
          <label class="form-label">Patient ID</label>
          <select v-model="appointmentForm.patientID" type="number" class="form-control" required ></select>

        </div>
        <div class="mb-2">
          <label class="form-label">Doctor ID</label>
          <input v-model="appointmentForm.doctorID" type="number" class="form-control" required />
        </div>
        <div class="mb-2">
          <label class="form-label">Appointment Date</label>
          <input v-model="appointmentForm.appointmentDate" type="date" class="form-control" required />
        </div>
        <div class="mb-2">
          <label class="form-label">Appointment Time</label>
          <input v-model="appointmentForm.appointmentTime" type="time" class="form-control" required />
        </div>
        <button type="submit" class="btn btn-success">
          {{ editMode ? "Update" : "Save" }}
        </button>
        <button v-if="editMode" type="button" class="btn btn-secondary ms-2" @click="resetForm">Cancel</button>
      </form>
    </div>

    <!-- Appointment List Table -->
    <div class="card p-3">
      <h4 class="text-primary">Appointments List</h4>
      <table class="table table-bordered">
        <thead class="table-light">
          <tr>
            <th>ID</th>
            <th>PatientID</th>
            <th>DoctorID</th>
            <th>Date</th>
            <th>Time</th>
            <th>Actions</th>
          </tr>
        </thead>
        <tbody>
          <tr v-for="appt in appointments" :key="appt.appointmentID">
            <td>{{ appt.appointmentID }}</td>
            <td>{{ appt.patientID }}</td>
            <td>{{ appt.doctorID }}</td>
            <td>{{ appt.appointmentDate.split('T')[0] }}</td>
            <td>{{ appt.appointmentTime }}</td>
            <td>
              <button class="btn btn-warning btn-sm me-2" @click="editAppointment(appt)">Edit</button>
              <button class="btn btn-danger btn-sm" @click="deleteAppointment(appt.appointmentID)">Delete</button>
            </td>
          </tr>
          <tr v-if="appointments.length === 0">
            <td colspan="6" class="text-center">No appointments found.</td>
          </tr>
        </tbody>
      </table>
    </div>
  </div>
</template>

<script>
import axios from "axios";

export default {
  name: "AppoinmentCrud",
  data() {
    return {
      appointments: [],
      appointmentForm: {
        appointmentID: 0,
        patientID: "",
        doctorID: "",
        appointmentDate: "",
        appointmentTime: "",
      },
      editMode: false,
      apiUrl: "https://localhost:7200/api/Appoinment", // 🔹 Adjust port if needed
    };
  },
  mounted() {
    this.fetchAppointments();
  },
  methods: {
    async fetchAppointments() {
      try {
        const response = await axios.get(this.apiUrl);
        this.appointments = response.data;
      } catch (error) {
        console.error("Error fetching appointments:", error);
      }
    },
    async handleSubmit() {
      if (this.editMode) {
        await this.updateAppointment();
      } else {
        await this.createAppointment();
      }
    },
    async createAppointment() {
      try {
        const response = await axios.post(this.apiUrl, this.appointmentForm);
        this.appointments.push(response.data);
        this.resetForm();
      } catch (error) {
        console.error("Error creating appointment:", error);
      }
    },
    async updateAppointment() {
      try {
        await axios.put(`${this.apiUrl}/${this.appointmentForm.appointmentID}`, this.appointmentForm);
        this.fetchAppointments();
        this.resetForm();
      } catch (error) {
        console.error("Error updating appointment:", error);
      }
    },
    async deleteAppointment(id) {
      if (!confirm("Are you sure you want to delete this appointment?")) return;
      try {
        await axios.delete(`${this.apiUrl}/${id}`);
        this.appointments = this.appointments.filter((appt) => appt.appointmentID !== id);
      } catch (error) {
        console.error("Error deleting appointment:", error);
      }
    },
    editAppointment(appt) {
      this.editMode = true;
      this.appointmentForm = {
        appointmentID: appt.appointmentID,
        patientID: appt.patientID,
        doctorID: appt.doctorID,
        appointmentDate: appt.appointmentDate.split("T")[0], // ✅ keep only date
        appointmentTime: appt.appointmentTime,
      };
    },
    resetForm() {
      this.editMode = false;
      this.appointmentForm = {
        appointmentID: 0,
        patientID: "",
        doctorID: "",
        appointmentDate: "",
        appointmentTime: "",
      };
    },
  },
};
</script>

<style>
.container {
  max-width: 900px;
}
</style>
