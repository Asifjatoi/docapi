<template>
  <div class="container">
    <!-- Patient Form -->
    <form @submit.prevent="handleSubmit">
      <label>First Name</label>
      <input
        type="text"
        v-model="form.FirstName"
        placeholder="Enter First Name"
      />

      <label>Last Name</label>
      <input
        type="text"
        v-model="form.LastName"
        placeholder="Enter Last Name"
      />

      <label>Email</label>
      <input
        type="text"
        v-model="form.Email"
        placeholder="Enter Email"
      />

      <label>Room</label>
      <MultiSelect
        v-model="form.RoomID"
        :options="Rooms"
        :multiple="false"
        label="RoomNumber"
        track-by="RoomID"
        value-prop="RoomID"
        placeholder="Select Room"
      />

      <button type="submit">
        {{ form.PatientID && form.PatientID !== 0 ? "Update" : "Add" }} Patient
      </button>
    </form>

    <h2>Patient List</h2>
    <table>
      <thead>
        <tr>
          <th>FirstName</th>
          <th>LastName</th>
          <th>Email</th>
          <th>Room</th>
          <th>Action</th>
        </tr>
      </thead>
      <tbody>
        <tr v-for="i in Patients" :key="i.PatientID">
          <td>{{ i.FirstName }}</td>
          <td>{{ i.LastName }}</td>
          <td>{{ i.Email }}</td>
          <td>{{ i.Room?.RoomNumber }}</td>
          <td>
            <button @click="edit(i)">Edit</button>
            <button @click="deletePatient(i.PatientID)">Delete</button>
          </td>
        </tr>
      </tbody>
    </table>
  </div>
</template>

<script>
import MultiSelect from "@vueform/multiselect"
import axios from "axios"

const API = "https://localhost:7200/api/Patient"
const ROOMAPI = "https://localhost:7200/api/Room"

export default {
  components: { MultiSelect },
  data() {
    return {
      Patients: [],
      Rooms: [],
      form: {
        PatientID: 0,
        RoomID: null,
        FirstName: "",
        LastName: "",
        Email: ""
      }
    }
  },
  mounted() {
    this.getPatients()
    this.getRooms()
  },
  methods: {
    // fetch rooms
    async getRooms() {
      const response = await axios.get(ROOMAPI)
      this.Rooms = response.data 
    },

    // fetch patients
    async getPatients() {
      const res = await axios.get(API)
      this.Patients = res.data
    },

    // add or update patient
    async handleSubmit() {
      if (this.form.PatientID && this.form.PatientID !== 0) {
        // update
        await axios.put(`${API}/${this.form.PatientID}`, this.form)
      } else {
        // create
        await axios.post(API, this.form)
      }
      this.resetForm()
      this.getPatients()
    },

    // edit existing patient
    edit(i) {
      this.form = { ...i } // ✅ shallow copy to avoid direct binding
    },

    // delete patient
    async deletePatient(id) {
      await axios.delete(`${API}/${id}`)
      this.getPatients()
    },

    // reset form
    resetForm() {
      this.form = {
        PatientID: 0,
        RoomID: null,
        FirstName: "",
        LastName: "",
        Email: ""
      }
    }
  }
}
</script>
