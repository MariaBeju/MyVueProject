<template>
  <div class="p-4">
    <div class="flex justify-content-between align-items-center mb-4">
      <h2 :style="{ color: '#c94f7c' }">Masini</h2>
      <Button
        label="Adauga Masina"
        icon="pi pi-plus"
        class="text-white"
        :style="{ backgroundColor: '#c94f7c', borderColor: '#c94f7c' }"
        @click="openModal"
      />
    </div>

    <DataTable :value="masini" :filters="filters" filterDisplay="row" responsiveLayout="scroll">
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

      <!-- Coloana Marca -->

      <Column
        field="Marca"
        :filter="true"
        @filter-menu-toggle.prevent.stop="onFilterIconClick"
        sortable
        :sortFunction="sortByString"
      >
        <template #header>
          <div class="flex flex-column align-items-center gap-1">
            <span>Marca</span>
            <div class="flex gap-1">
              <input
                type="radio"
                :name="'align-marca'"
                value="left"
                v-model="alignariColoane.Marca"
              />
              <input
                type="radio"
                :name="'align-marca'"
                value="center"
                v-model="alignariColoane.Marca"
              />
              <input
                type="radio"
                :name="'align-marca'"
                value="right"
                v-model="alignariColoane.Marca"
              />
            </div>
          </div>
        </template>
        <template #filter="slotProps">
          <div class="flex flex-column gap-2">
            <InputText
              v-model="filters.Marca.value"
              placeholder="Filtru Marca"
              class="w-full"
              @input="onFilterInput('Marca', $event.target.value)"
            />
          </div>
        </template>
        <template #body="slotProps">
          <div :style="{ textAlign: alignariColoane.Marca }">{{ slotProps.data.Marca }}</div>
        </template>
      </Column>

      <!-- Coloana Model -->
      <Column
        field="Model"
        :filter="true"
        showFilterMenuIcon="false"
        sortable
        :sortFunction="sortByString"
      >
        <template #header>
          <div class="flex flex-column align-items-center gap-1">
            <span>Model</span>
            <div class="flex gap-1">
              <input
                type="radio"
                :name="'align-model'"
                value="left"
                v-model="alignariColoane.Model"
              />
              <input
                type="radio"
                :name="'align-model'"
                value="center"
                v-model="alignariColoane.Model"
              />
              <input
                type="radio"
                :name="'align-model'"
                value="right"
                v-model="alignariColoane.Model"
              />
            </div>
          </div>
        </template>
        <template #filter="slotProps">
          <div class="flex flex-column gap-2">
            <InputText
              v-model="filters.Model.value"
              placeholder="Filtru Model"
              class="w-full"
              @input="onFilterInput('Model', $event.target.value)"
            />
          </div>
        </template>
        <template #body="slotProps">
          <div :style="{ textAlign: alignariColoane.Model }">{{ slotProps.data.Model }}</div>
        </template>
      </Column>

      <!-- Coloana An -->
      <Column
        field="An"
        :filter="true"
        showFilterMenuIcon="false"
        sortable
        :sortFunction="sortByString"
      >
        <template #header>
          <div class="flex flex-column align-items-center gap-1">
            <span>An</span>
            <div class="flex gap-1">
              <input type="radio" :name="'align-an'" value="left" v-model="alignariColoane.An" />
              <input type="radio" :name="'align-an'" value="center" v-model="alignariColoane.An" />
              <input type="radio" :name="'align-an'" value="right" v-model="alignariColoane.An" />
            </div>
          </div>
        </template>
        <template #filter="slotProps">
          <div class="flex flex-column gap-2">
            <InputText
              v-model="filters.An.value"
              placeholder="Filtru An"
              class="w-full"
              @input="onFilterInput('An', $event.target.value)"
            />
          </div>
        </template>
        <template #body="slotProps">
          <div :style="{ textAlign: alignariColoane.An }">{{ slotProps.data.An }}</div>
        </template>
      </Column>

      <!-- Coloana Motor -->
      <Column
        field="Motor"
        :filter="true"
        showFilterMenuIcon="false"
        sortable
        :sortFunction="sortByString"
      >
        <template #header>
          <div class="flex flex-column align-items-center gap-1">
            <span>Motor</span>
            <div class="flex gap-1">
              <input
                type="radio"
                :name="'align-motor'"
                value="left"
                v-model="alignariColoane.Motor"
              />
              <input
                type="radio"
                :name="'align-motor'"
                value="center"
                v-model="alignariColoane.Motor"
              />
              <input
                type="radio"
                :name="'align-motor'"
                value="right"
                v-model="alignariColoane.Motor"
              />
            </div>
          </div>
        </template>
        <template #filter="slotProps">
          <div class="flex flex-column gap-2">
            <InputText
              v-model="filters.Motor.value"
              placeholder="Filtru Motor"
              class="w-full"
              @input="onFilterInput('Motor', $event.target.value)"
            />
          </div>
        </template>
        <template #body="slotProps">
          <div :style="{ textAlign: alignariColoane.Motor }">{{ slotProps.data.Motor }}</div>
        </template>
      </Column>

      <Column header="Poza">
        <template #body="slotProps">
          <img
            :src="PozaPath + (slotProps.data.Poza || 'NoImage.jpeg')"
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
      header="Formular Masina"
      :modal="true"
      :style="{ width: '500px' }"
    >
      <div class="p-fluid formgrid grid">
        <div class="field col-12 md:col-6">
          <label for="marca">Marca</label>
          <InputText id="marca" v-model="form.Marca" :class="{ 'p-invalid': errors.Marca }" />
          <small v-if="errors.Marca" class="p-error">{{ errors.Marca }}</small>
        </div>
        <div class="field col-12 md:col-6">
          <label for="model">Model</label>
          <InputText id="model" v-model="form.Model" :class="{ 'p-invalid': errors.Model }" />
          <small v-if="errors.Model" class="p-error">{{ errors.Model }}</small>
        </div>
        <div class="field col-12">
          <label for="an">An</label>
          <InputNumber
            id="an"
            v-model="form.An"
            :min="1900"
            :max="new Date().getFullYear()"
            :useGrouping="false"
            :allowEmpty="true"
            mode="decimal"
            :class="{ 'p-invalid': errors.An }"
          />
          <small v-if="errors.An" class="p-error">{{ errors.An }}</small>
        </div>
        <div class="field col-12">
          <label for="motor">Motor</label>
          <InputNumber
            id="motor"
            v-model="form.Motor"
            :min="0"
            :useGrouping="false"
            :allowEmpty="true"
            mode="decimal"
            :class="{ 'p-invalid': errors.Motor }"
          />
          <small v-if="errors.Motor" class="p-error">{{ errors.Motor }}</small>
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
            @click="saveMasina"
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
      <h3 class="m-0 text-lg font-medium">Sterge masina</h3>
    </template>

    <p class="mt-3 mb-4">
      Sunteti sigur ca doriti sa stergeti masina
      <strong>{{ selectedMasina.Marca }} {{ selectedMasina.Model }}</strong
      >, din anul <strong>{{ selectedMasina.An }}</strong
      >, cu identificatorul <strong>#{{ selectedMasina.Id }}</strong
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
import InputNumber from 'primevue/inputnumber'

// Importam componentele PrimeVue
import Button from 'primevue/button'
import Dialog from 'primevue/dialog'
import InputText from 'primevue/inputtext'
import DataTable from 'primevue/datatable'
import Column from 'primevue/column'

// Toast pentru notificari
const toast = useToast()

// Lista masinilor afisate in tabel
const masini = ref([])

// Variabile pentru controlul starii
const showModal = ref(false)
const activeDropdown = ref(null)
const PozaPath = variables.POZA_URL

const fileInput = ref(null)
const fileName = ref('')

// Form pentru adaugare/editare masina
const form = reactive({
  Id: 0,
  Marca: '',
  Model: '',
  An: null,
  Motor: null,
  Poza: '',
})

// Erori pentru validare formular
const errors = reactive({
  Marca: '',
  Model: '',
  An: '',
  Motor: '',
})

// Afiseaza modalul de stergere
const showDeleteModal = ref(false)

// Masina selectata pentru stergere
const selectedMasina = reactive({
  Id: 0,
  Marca: '',
  Model: '',
  An: '',
})

// Alinierea textului in coloanele DataTable - aliniere
const alignariColoane = ref({
  Id: 'left',
  Marca: 'left',
  Model: 'left',
  An: 'left',
  Motor: 'left',
})

// Filtrele aplicate in DataTable
const filters = ref({
  Id: { value: null, matchMode: FilterMatchMode.EQUALS },
  Marca: { value: null, matchMode: FilterMatchMode.CONTAINS },
  Model: { value: null, matchMode: FilterMatchMode.CONTAINS },
  An: { value: null, matchMode: FilterMatchMode.CONTAINS },
  Motor: { value: null, matchMode: FilterMatchMode.CONTAINS },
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
const onEditDropdownClick = (masina) => {
  editMasina(masina)
  activeDropdown.value = null
}

// Butonul "Sterge" din dropdown
const onDeleteDropdownClick = (masina) => {
  deleteMasina(masina)
  activeDropdown.value = null
}

// Confirma stergerea unei masini
const confirmDelete = () => {
  axios.delete(`${variables.API_URL}masini/${selectedMasina.Id}`).then(() => {
    refreshData()
    showDeleteModal.value = false
    toast.add({
      severity: 'success',
      summary: 'Sters',
      detail: 'Masina a fost stearsa cu succes.',
      life: 3000,
    })
  })
}

// Validare formular si salvare masina
const saveMasina = () => {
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
    form.Poza = 'NoImage.jpeg'
  }

  const request =
    form.Id === 0
      ? axios.post(`${variables.API_URL}masini`, form)
      : axios.put(`${variables.API_URL}masini/${form.Id}`, form)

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

// Validează formularul (toate câmpurile obligatorii)
const validateForm = () => {
  resetErrors()
  let valid = true

  const nameRegex = /^[A-Z][a-zA-Z\s-]*$/
  const currentYear = new Date().getFullYear()
  const modelRegex = /^[A-Za-z0-9\-]+$/

  // Marca
  if (!form.Marca || !nameRegex.test(form.Marca.trim())) {
    errors.Marca = 'Marca trebuie sa inceapa cu litera mare si sa contina doar litere.'
    valid = false
  }

  // Model
  if (!form.Model || !modelRegex.test(form.Model.trim())) {
    errors.Model = 'Modelul poate contine litere, cifre si cratime.'
    valid = false
  }

  // An
  if (
    !form.An ||
    isNaN(form.An) ||
    !Number.isInteger(form.An) ||
    form.An.toString().length !== 4 ||
    form.An < 1900 ||
    form.An > currentYear
  ) {
    errors.An = `Anul trebuie sa fie un numar intreg intre 1900 si ${currentYear}.`
    valid = false
  }

  // Motor
  if (!form.Motor || isNaN(form.Motor) || form.Motor < 500 || form.Motor > 10000) {
    errors.Motor = 'Capacitatea motorului trebuie sa fie intre 500 si 10000 cm³.'
    valid = false
  }

  return valid
}

// Resetează mesajele de eroare din formular
const resetErrors = () => {
  errors.Marca = ''
  errors.Model = ''
  errors.An = ''
  errors.Motor = ''
}

//////////// de aici nu a mai fost in ordine

// Reincarca lista de masini de la API
const refreshData = () => {
  axios.get(`${variables.API_URL}masini`).then((res) => {
    masini.value = res.data
  })
}

// Reseteaza complet formularul (valori goale + fara erori)
const resetForm = () => {
  Object.assign(form, {
    Id: 0,
    Marca: '',
    Model: '',
    An: null,
    Motor: null,
    Poza: '',
  })
  resetErrors()
}

// Deschide formularul in modul editare pentru o masina selectata
const editMasina = (pers) => {
  Object.assign(form, pers)
  resetErrors()
  isEdit.value = true
  showModal.value = true
  activeDropdown.value = null
}

// Deschide fereastra de confirmare pentru stergerea unei masini
const deleteMasina = (masina) => {
  Object.assign(selectedMasina, masina)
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
