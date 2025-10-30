<template>
  <div class="container mt-4">
    <h2 class="text-success mb-3">Patients List</h2>

    <!-- Add / Update Patient Form -->
    <div class="card p-3 mb-4">
      <h4 class="text-primary">
        {{ editMode ? "Update Patient" : "Add New Patient" }}
      </h4>
      <form @submit.prevent="editMode ? updatePatient() : addPatient()">
        <div class="mb-3">
          <label class="form-label">First Name</label>
          <input
            v-model="formPatient.firstName"
            type="text"
            class="form-control"
            required
          />
        </div>

        <div class="mb-3">
          <label class="form-label">Last Name</label>
          <input
            v-model="formPatient.lastName"
            type="text"
            class="form-control"
            required
          />
        </div>

        <div class="mb-3">
          <label class="form-label">Email</label>
          <input
            v-model="formPatient.email"
            type="email"
            class="form-control"
            required
          />
        </div>

        <div class="mb-3">
          <label class="form-label">Room ID</label>
          <input
            v-model.number="formPatient.roomID"
            type="number"
            class="form-control"
            required
          />
        </div>

        <button type="submit" class="btn btn-success me-2">
          {{ editMode ? "Update" : "Save" }}
        </button>
        <button
          v-if="editMode"
          type="button"
          @click="cancelEdit"
          class="btn btn-secondary"
        >
          Cancel
        </button>
      </form>
    </div>

    <!-- Patients List -->
    <div v-if="loading">Loading patients...</div>
    <div v-else-if="error" class="text-danger">{{ error }}</div>

    <table class="table table-bordered" v-else>
      <thead class="table-success">
        <tr>
          <th>FirstName</th>
          <th>LastName</th>
          <th>Email</th>
          <th>RoomID</th>
          <th>Actions</th>
        </tr>
      </thead>
      <tbody>
        <tr v-for="p in patients" :key="p.patientID">
          <td>{{ p.firstName }}</td>
          <td>{{ p.lastName }}</td>
          <td>{{ p.email }}</td>
          <td>{{ p.roomID }}</td>
          <td>
            <button class="btn btn-sm btn-warning me-2" @click="editPatient(p)">
              Edit
            </button>
            <button
              class="btn btn-sm btn-danger"
              @click="deletePatient(p.patientID)"
            >
              Delete
            </button>
          </td>
        </tr>
      </tbody>
    </table>
  </div>
</template>

<script>
import axios from "axios";

export default {
  name: "PatientList",
  data() {
    return {
      patients: [],
      loading: true,
      error: null,
      editMode: false,
      formPatient: {
        patientID: 0,
        firstName: "",
        lastName: "",
        email: "",
        roomID: null,
      },
    };
  },
  methods: {
    // GET all patients
    async fetchPatients() {
      try {
        const response = await axios.get("https://localhost:7200/api/Patient");
        this.patients = response.data;
      } catch (err) {
        this.error = "Failed to fetch patients";
        console.error(err);
      } finally {
        this.loading = false;
      }
    },

    // POST - Add new patient
    async addPatient() {
      try {
        await axios.post("https://localhost:7200/api/Patient", this.formPatient);
        this.resetForm();
        this.fetchPatients();
      } catch (err) {
        console.error("Failed to add patient:", err);
        alert("Error adding patient");
      }
    },

    // When clicking edit button → fill form with existing data
    editPatient(patient) {
      this.editMode = true;
      this.formPatient = {
        patientID: patient.patientID,
        firstName: patient.firstName,
        lastName: patient.lastName,
        email: patient.email,
        roomID: patient.roomID,
      };
    },

    // PUT - Update patient
    async updatePatient() {
      try {
        await axios.put(
          `https://localhost:7200/api/Patient/${this.formPatient.patientID}`,
          this.formPatient
        );
        this.resetForm();
        this.fetchPatients();
      } catch (err) {
        console.error("Failed to update patient:", err);
        alert("Error updating patient");
      }
    },

    // DELETE - Remove patient
    async deletePatient(id) {
      if (!confirm("Are you sure you want to delete this patient?")) return;
      try {
        await axios.delete(`https://localhost:7200/api/Patient/${id}`);
        this.fetchPatients();
      } catch (err) {
        console.error("Failed to delete patient:", err);
        alert("Error deleting patient");
      }
    },

    // Reset form after Add/Update
    resetForm() {
      this.editMode = false;
      this.formPatient = {
        patientID: null,
        firstName: "",
        lastName: "",
        email: "",
        roomID: null,
      };
    },

    cancelEdit() {
      this.resetForm();
    },
  },
  mounted() {
    this.fetchPatients();
  },
};
</script>
