<template>
  <div class="p-4">
    <div class="flex justify-content-between align-items-center mb-4">
      <h2 :style="{ color: '#c94f7c' }">Persoane</h2>
      <Button
        label="Adauga Persoana"
        icon="pi pi-plus"
        class="text-white"
        :style="{ backgroundColor: '#c94f7c', borderColor: '#c94f7c' }"
        @click="openModal"
      />
    </div>

    <DataTable :value="persoane" :filters="filters" filterDisplay="row" responsiveLayout="scroll">
      <!-- Coloana ID -->
      <Column
        field="Id"
        dataType="numeric"
        :filter="true"
        showFilterMenuIcon="false"
        sortable
        :sortFunction="sortByString"
      >
        <template #header>
          <div class="flex flex-column align-items-center gap-1">
            <span>ID</span>
            <div class="flex gap-1">
              <input type="radio" :name="'align-id'" value="left" v-model="alignariColoane.Id" />
              <input type="radio" :name="'align-id'" value="center" v-model="alignariColoane.Id" />
              <input type="radio" :name="'align-id'" value="right" v-model="alignariColoane.Id" />
            </div>
          </div>
        </template>
        <template #filter="slotProps">
          <div class="flex flex-column gap-2">
            <InputText
              v-model="filters.Id.value"
              type="number"
              placeholder="Filtru ID"
              class="w-full"
              @input="onFilterInput('Id', $event.target.value)"
            />
          </div>
        </template>
        <template #body="slotProps">
          <div :style="{ textAlign: alignariColoane.Id }">{{ slotProps.data.Id }}</div>
        </template>
      </Column>

      <!-- Coloana Nume -->

      <Column
        field="Nume"
        :filter="true"
        @filter-menu-toggle.prevent.stop="onFilterIconClick"
        sortable
        :sortFunction="sortByString"
      >
        <template #header>
          <div class="flex flex-column align-items-center gap-1">
            <span>Nume</span>
            <div class="flex gap-1">
              <input
                type="radio"
                :name="'align-nume'"
                value="left"
                v-model="alignariColoane.Nume"
              />
              <input
                type="radio"
                :name="'align-nume'"
                value="center"
                v-model="alignariColoane.Nume"
              />
              <input
                type="radio"
                :name="'align-nume'"
                value="right"
                v-model="alignariColoane.Nume"
              />
            </div>
          </div>
        </template>
        <template #filter="slotProps">
          <div class="flex flex-column gap-2">
            <InputText
              v-model="filters.Nume.value"
              placeholder="Filtru Nume"
              class="w-full"
              @input="onFilterInput('Nume', $event.target.value)"
            />
          </div>
        </template>
        <template #body="slotProps">
          <div :style="{ textAlign: alignariColoane.Nume }">{{ slotProps.data.Nume }}</div>
        </template>
      </Column>

      <!-- Coloana Prenume -->
      <Column
        field="Prenume"
        :filter="true"
        showFilterMenuIcon="false"
        sortable
        :sortFunction="sortByString"
      >
        <template #header>
          <div class="flex flex-column align-items-center gap-1">
            <span>Prenume</span>
            <div class="flex gap-1">
              <input
                type="radio"
                :name="'align-prenume'"
                value="left"
                v-model="alignariColoane.Prenume"
              />
              <input
                type="radio"
                :name="'align-prenume'"
                value="center"
                v-model="alignariColoane.Prenume"
              />
              <input
                type="radio"
                :name="'align-prenume'"
                value="right"
                v-model="alignariColoane.Prenume"
              />
            </div>
          </div>
        </template>
        <template #filter="slotProps">
          <div class="flex flex-column gap-2">
            <InputText
              v-model="filters.Prenume.value"
              placeholder="Filtru Prenume"
              class="w-full"
              @input="onFilterInput('Prenume', $event.target.value)"
            />
          </div>
        </template>
        <template #body="slotProps">
          <div :style="{ textAlign: alignariColoane.Prenume }">{{ slotProps.data.Prenume }}</div>
        </template>
      </Column>

      <!-- Coloana Adresa -->
      <Column
        field="Adresa"
        :filter="true"
        showFilterMenuIcon="false"
        sortable
        :sortFunction="sortByString"
      >
        <template #header>
          <div class="flex flex-column align-items-center gap-1">
            <span>Adresa</span>
            <div class="flex gap-1">
              <input
                type="radio"
                :name="'align-adresa'"
                value="left"
                v-model="alignariColoane.Adresa"
              />
              <input
                type="radio"
                :name="'align-adresa'"
                value="center"
                v-model="alignariColoane.Adresa"
              />
              <input
                type="radio"
                :name="'align-adresa'"
                value="right"
                v-model="alignariColoane.Adresa"
              />
            </div>
          </div>
        </template>
        <template #filter="slotProps">
          <div class="flex flex-column gap-2">
            <InputText
              v-model="filters.Adresa.value"
              placeholder="Filtru Adresa"
              class="w-full"
              @input="onFilterInput('Adresa', $event.target.value)"
            />
          </div>
        </template>
        <template #body="slotProps">
          <div :style="{ textAlign: alignariColoane.Adresa }">{{ slotProps.data.Adresa }}</div>
        </template>
      </Column>

      <!-- Coloana Email -->
      <Column
        field="Email"
        :filter="true"
        showFilterMenuIcon="false"
        sortable
        :sortFunction="sortByString"
      >
        <template #header>
          <div class="flex flex-column align-items-center gap-1">
            <span>Email</span>
            <div class="flex gap-1">
              <input
                type="radio"
                :name="'align-email'"
                value="left"
                v-model="alignariColoane.Email"
              />
              <input
                type="radio"
                :name="'align-email'"
                value="center"
                v-model="alignariColoane.Email"
              />
              <input
                type="radio"
                :name="'align-email'"
                value="right"
                v-model="alignariColoane.Email"
              />
            </div>
          </div>
        </template>
        <template #filter="slotProps">
          <div class="flex flex-column gap-2">
            <InputText
              v-model="filters.Email.value"
              placeholder="Filtru Email"
              class="w-full"
              @input="onFilterInput('Email', $event.target.value)"
            />
          </div>
        </template>
        <template #body="slotProps">
          <div :style="{ textAlign: alignariColoane.Email }">{{ slotProps.data.Email }}</div>
        </template>
      </Column>

      <Column header="Poza">
        <template #body="slotProps">
          <img
            :src="PozaPath + (slotProps.data.Poza || 'Anonymous.png')"
            width="50"
            height="50"
            class="border-circle"
            style="object-fit: cover"
          />
        </template>
      </Column>
      <Column header="Actiuni">
        <template #body="slotProps">
          <div class="relative">
            <!-- Buton Actiuni -->
            <Button
              type="button"
              label="Actiuni"
              icon="pi pi-bars"
              :style="{ color: '#c94f7c', borderColor: '#c94f7c' }"
              @click.stop="toggleDropdown(slotProps.data)"
              class="p-button-sm p-button-text"
            />

            <!-- Dropdown cu butoane -->
            <div
              v-if="activeDropdown === slotProps.data.Id"
              v-click-outside="() => (activeDropdown = null)"
              class="absolute left-0 mt-2 bg-white shadow-3 border border-gray-300 rounded-md p-2 z-50 w-36 flex flex-column gap-2"
              style="top: 100%; z-index: 9999"
            >
              <Button
                label="Modifica"
                class="p-button-sm w-full text-white"
                :style="{ backgroundColor: '#c94f7c', borderColor: '#c94f7c' }"
                @click="onEditDropdownClick(slotProps.data)"
              />
              <Button
                label="Sterge"
                class="p-button-sm w-full text-white"
                :style="{ backgroundColor: '#c94f7c', borderColor: '#c94f7c' }"
                @click="onDeleteDropdownClick(slotProps.data)"
              />
            </div>
          </div>
        </template>
      </Column>
    </DataTable>

    <!-- Dialog pentru Adaugare/Modificare -->
    <Dialog
      v-model:visible="showModal"
      header="Formular Persoana"
      :modal="true"
      :style="{ width: '500px' }"
    >
      <div class="p-fluid formgrid grid">
        <div class="field col-12 md:col-6">
          <label for="nume">Nume</label>
          <InputText id="nume" v-model="form.Nume" :class="{ 'p-invalid': errors.Nume }" />
          <small v-if="errors.Nume" class="p-error">{{ errors.Nume }}</small>
        </div>
        <div class="field col-12 md:col-6">
          <label for="prenume">Prenume</label>
          <InputText id="prenume" v-model="form.Prenume" :class="{ 'p-invalid': errors.Prenume }" />
          <small v-if="errors.Prenume" class="p-error">{{ errors.Prenume }}</small>
        </div>
        <div class="field col-12">
          <label for="adresa">Adresa</label>
          <InputText id="adresa" v-model="form.Adresa" :class="{ 'p-invalid': errors.Adresa }" />
          <small v-if="errors.Adresa" class="p-error">{{ errors.Adresa }}</small>
        </div>
        <div class="field col-12">
          <label for="email">Email</label>
          <InputText id="email" v-model="form.Email" :class="{ 'p-invalid': errors.Email }" />
          <small v-if="errors.Email" class="p-error">{{ errors.Email }}</small>
        </div>
        <div class="field col-12">
          <label for="poza">Poza</label>
          <InputText id="poza" v-model="form.Poza" disabled />
          <div class="mt-2 flex items-center gap-3">
            <button type="button" @click="triggerFileInput" class="btn-select-file">
              Alege fisier
            </button>
            <span>{{ fileName }}</span>
            <input
              type="file"
              accept="image/*"
              ref="fileInput"
              @change="handleFileUpload"
              style="display: none"
            />
          </div>
        </div>
        <div class="field col-12 mt-3">
          <Button
            :label="isEdit ? 'Salveaza' : 'Adauga'"
            icon="pi pi-check"
            @click="savePersoana"
            :style="{ backgroundColor: '#c94f7c', borderColor: '#c94f7c' }"
          />
        </div>
      </div>
    </Dialog>
  </div>

  <!-- Dialog confirmare stergere -->
  <Dialog
    v-model:visible="showDeleteModal"
    modal
    :style="{ width: '35rem', boxShadow: 'none', border: 'none' }"
    class="p-4"
  >
    <template #header>
      <h3 class="m-0 text-lg font-medium">Sterge persoana</h3>
    </template>

    <p class="mt-3 mb-4">
      Sunteti sigur ca doriti sa stergeti persoana
      <strong>{{ selectedPersoana.Nume }} {{ selectedPersoana.Prenume }}</strong
      >, domiciliata in <strong>{{ selectedPersoana.Adresa }}</strong
      >, cu identificatorul <strong>#{{ selectedPersoana.Id }}</strong
      >?
    </p>

    <div class="mt-2 flex justify-content-end gap-2">
      <Button
        label="Sterge"
        icon="pi pi-trash"
        severity="danger"
        :style="{ backgroundColor: '#c94f7c', borderColor: '#c94f7c' }"
        @click="confirmDelete"
      />
    </div>
  </Dialog>
</template>

<script setup>
// Importam functiile si modulele necesare din Vue si biblioteci externe
import { ref, reactive, onMounted } from 'vue'
import axios from 'axios'
import { variables } from '../config'
import { FilterMatchMode } from 'primevue/api'
import { useToast } from 'primevue/usetoast'

// Importam componentele PrimeVue
import Button from 'primevue/button'
import Dialog from 'primevue/dialog'
import InputText from 'primevue/inputtext'
import DataTable from 'primevue/datatable'
import Column from 'primevue/column'

// Toast pentru notificari
const toast = useToast()

// Lista persoanelor afisate in tabel
const persoane = ref([])

// Variabile pentru controlul starii
const showModal = ref(false)
const activeDropdown = ref(null)
const PozaPath = variables.POZA_URL

const fileInput = ref(null)
const fileName = ref('')

// Form pentru adaugare/editare persoana
const form = reactive({
  Id: 0,
  Nume: '',
  Prenume: '',
  Adresa: '',
  Email: '',
  Poza: '',
})

// Erori pentru validare formular
const errors = reactive({
  Nume: '',
  Prenume: '',
  Adresa: '',
  Email: '',
})

// Afiseaza modalul de stergere
const showDeleteModal = ref(false)

// Persoana selectata pentru stergere
const selectedPersoana = reactive({
  Id: 0,
  Nume: '',
  Prenume: '',
  Adresa: '',
})

// Alinierea textului in coloanele DataTable - aliniere
const alignariColoane = ref({
  Id: 'left',
  Nume: 'left',
  Prenume: 'left',
  Adresa: 'left',
  Email: 'left',
})

// Filtrele aplicate in DataTable
const filters = ref({
  Id: { value: null, matchMode: FilterMatchMode.EQUALS },
  Nume: { value: null, matchMode: FilterMatchMode.CONTAINS },
  Prenume: { value: null, matchMode: FilterMatchMode.CONTAINS },
  Adresa: { value: null, matchMode: FilterMatchMode.CONTAINS },
  Email: { value: null, matchMode: FilterMatchMode.CONTAINS },
})

// Selecteaza fisierul de pe calculator -- nu stiu sigur daca trebe
function triggerFileInput() {
  fileInput.value?.click()
}

// Se apeleaza cand se incarca componenta pentru a obtine datele
onMounted(() => {
  refreshData()
})

// Deschide dialogul pentru adaugare
const openModal = () => {
  resetForm()
  isEdit.value = false
  showModal.value = true
}

// Comportamentul pentru butonul dropdown "Actiuni"
function toggleDropdown(row) {
  if (row === null) {
    activeDropdown.value = null
  } else {
    activeDropdown.value = activeDropdown.value === row.Id ? null : row.Id
  }
}

// Butonul "Modifica" din dropdown
const onEditDropdownClick = (persoana) => {
  editPersoana(persoana)
  activeDropdown.value = null
}

// Butonul "Sterge" din dropdown
const onDeleteDropdownClick = (persoana) => {
  deletePersoana(persoana)
  activeDropdown.value = null
}

// Confirma stergerea unei persoane
const confirmDelete = () => {
  axios.delete(`${variables.API_URL}persoana/${selectedPersoana.Id}`).then(() => {
    refreshData()
    showDeleteModal.value = false
    toast.add({
      severity: 'success',
      summary: 'Sters',
      detail: 'Persoana a fost stearsa cu succes.',
      life: 3000,
    })
  })
}

// Validare formular si salvare persoana
const savePersoana = () => {
  if (!validateForm()) {
    toast.add({
      severity: 'error',
      summary: 'Eroare',
      detail: 'Completeaza corect toate campurile obligatorii.',
      life: 3000,
    })
    return
  }

  if (!form.Poza || form.Poza.trim() === '') {
    form.Poza = 'Anonymous.png'
  }

  const request =
    form.Id === 0
      ? axios.post(`${variables.API_URL}persoana`, form)
      : axios.put(`${variables.API_URL}persoana/${form.Id}`, form)

  request.then(() => {
    showModal.value = false
    refreshData()
    resetForm()
    toast.add({
      severity: 'success',
      summary: 'Succes',
      detail: 'Datele au fost salvate cu succes.',
      life: 3000,
    })
  })
}

// Valideaza formularul (toate campurile obligatorii)
const validateForm = () => {
  resetErrors()

  let valid = true
  const nameRegex = /^[A-Z][a-zA-Z]+$/
  const emailRegex = /^[^@\s]+@[^@\s]+\.[^@\s]+$/

  if (!nameRegex.test(form.Nume.trim())) {
    errors.Nume = 'Numele trebuie sa inceapa cu litera mare si sa contina doar litere.'
    valid = false
  }
  if (!nameRegex.test(form.Prenume.trim())) {
    errors.Prenume = 'Prenumele trebuie sa inceapa cu litera mare si sa contina doar litere.'
    valid = false
  }
  if (form.Adresa.trim().length < 5) {
    errors.Adresa = 'Adresa trebuie sa aiba cel putin 5 caractere.'
    valid = false
  }
  if (!emailRegex.test(form.Email.trim())) {
    errors.Email = 'Email invalid.'
    valid = false
  }

  return valid
}

// Sorteaza dupa string (pentru campuri text)
function sortByString(event) {
  event.data.sort((a, b) => {
    const valueA = a[event.field]?.toLowerCase() ?? ''
    const valueB = b[event.field]?.toLowerCase() ?? ''

    let result = 0
    if (valueA > valueB) result = 1
    else if (valueA < valueB) result = -1

    return event.order * result
  })
}

// Comportamentul pentru input filtrare
function onFilterInput(field, value) {
  filters.value[field].value = value
}

// Reseteaza mesajele de eroare din formular
const resetErrors = () => {
  errors.Nume = ''
  errors.Prenume = ''
  errors.Adresa = ''
  errors.Email = ''
}

//////////// de aici nu a mai fost in ordine

// Reincarca lista de persoane de la API
const refreshData = () => {
  axios.get(`${variables.API_URL}persoana`).then((res) => {
    persoane.value = res.data
  })
}

// Reseteaza complet formularul (valori goale + fara erori)
const resetForm = () => {
  Object.assign(form, {
    Id: 0,
    Nume: '',
    Prenume: '',
    Adresa: '',
    Email: '',
    Poza: '',
  })
  resetErrors()
}

// Deschide formularul in modul editare pentru o persoana selectata
const editPersoana = (pers) => {
  Object.assign(form, pers)
  resetErrors()
  isEdit.value = true
  showModal.value = true
  activeDropdown.value = null
}

// Deschide fereastra de confirmare pentru stergerea unei persoane
const deletePersoana = (persoana) => {
  Object.assign(selectedPersoana, persoana)
  showDeleteModal.value = true
}

// Gestioneaza fisierul incarcat
const handleFileUpload = (e) => {
  const file = e.target.files[0]
  if (!file) return

  const formData = new FormData()
  formData.append('file', file)

  axios
    .post(`${variables.API_URL}masini/salveazapoza`, formData, {
      headers: {
        'Content-Type': 'multipart/form-data',
      },
    })
    .then((res) => {
      form.Poza = res.data // presupunem că serverul returnează numele fișierului salvat
    })
    .catch((error) => {
      console.error('Eroare la upload poza:', error)
      // eventual afișează o notificare sau setează o eroare în UI
    })
}
// Opreste comportamentul implicit la click pe icon-ul de filtrare (placeholder)
function onFilterIconClick(event) {
  // Nu facem nimic aici, doar oprim propagarea si default-ul
}

// Sorteaza numeric valorile din coloana (manual, ascendent sau descendent)
function sortByNumber(event) {
  event.data.sort((a, b) => {
    const valueA = a[event.field] ?? 0
    const valueB = b[event.field] ?? 0

    return (valueA - valueB) * event.order
  })
}

// Indicator pentru modul de editare (true = editare, false = adaugare)
const isEdit = ref(false)
</script>

<style scoped>
/* === General === */
img.object-cover {
  object-fit: cover;
  max-width: 100%;
  height: auto;
}

/* === Mobil: ecrane sub 768px === */
@media screen and (max-width: 768px) {
  /* Titlu si buton Adauga – stivuite */
  .header-flex {
    flex-direction: column !important;
    align-items: flex-start !important;
    gap: 1rem;
  }

  .full-width-btn {
    width: 100% !important;
  }

  /* Dialoguri pe toata latimea */
  .p-dialog {
    width: 90vw !important;
    max-width: 100% !important;
  }

  /* Tabela scrollabila */
  .p-datatable-wrapper {
    overflow-x: auto !important;
  }

  /* Dropdown Actiuni */
  .dropdown-actiuni {
    max-width: 90vw !important;
  }

  /* Coloane ascunse pe mobil (optional) */
  .col-hide-mobile {
    display: none !important;
  }
}

input[type='radio'] {
  appearance: none;
  width: 10px;
  height: 10px;
  border-radius: 50%;
  border: 1px solid #999;
  background: white;
  cursor: pointer;
  outline: none;
}

input[type='radio']:checked {
  background-color: #c94f7c;
  border-color: #c94f7c;
}

/* === Tableta: 768px – 1024px === */
@media screen and (min-width: 769px) and (max-width: 1024px) {
  .p-dialog {
    width: 70vw !important;
  }

  .p-button {
    font-size: 0.9rem !important;
  }
}
</style>
