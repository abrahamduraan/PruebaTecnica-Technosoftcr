<template>
  <div class="page">
    <div class="page-header">
      <div class="page-title-wrap">
        <h1 class="page-title">Crear persona</h1>
        <p class="page-subtitle">
          Registra los datos generales y al menos una dirección principal.
        </p>
      </div>

      <button class="btn btn-outline" @click="goBack">
        Volver
      </button>
    </div>

    <form @submit.prevent="handleSubmit">
      <div v-if="errorMessage" class="alert alert-error">
        {{ errorMessage }}
      </div>

      <div v-if="successMessage" class="alert alert-success">
        {{ successMessage }}
      </div>

      <div class="card">
        <div class="card-section-header">
          <div>
            <h2 class="card-title">Datos personales</h2>
            <p class="card-description">
              Completa la información principal de la persona.
            </p>
          </div>
        </div>

        <div class="form-grid">
          <div class="field col-6">
            <label class="field-label">Identificación</label>
            <input
              v-model="form.identificacion"
              class="input"
              :class="{ 'input-error': fieldErrors.identificacion }"
              placeholder="Ingrese la identificación"
            />
            <small v-if="fieldErrors.identificacion" class="field-error">
              {{ fieldErrors.identificacion }}
            </small>
          </div>

          <div class="field col-6">
            <label class="field-label">Nombre</label>
            <input
              v-model="form.nombre"
              class="input"
              :class="{ 'input-error': fieldErrors.nombre }"
              placeholder="Ingrese el nombre"
            />
            <small v-if="fieldErrors.nombre" class="field-error">
              {{ fieldErrors.nombre }}
            </small>
          </div>

          <div class="field col-6">
            <label class="field-label">Apellidos</label>
            <input
              v-model="form.apellidos"
              class="input"
              :class="{ 'input-error': fieldErrors.apellidos }"
              placeholder="Ingrese los apellidos"
            />
            <small v-if="fieldErrors.apellidos" class="field-error">
              {{ fieldErrors.apellidos }}
            </small>
          </div>

          <div class="field col-6">
            <label class="field-label">Fecha de nacimiento</label>
            <input
              v-model="form.fecha_nacimiento"
              type="date"
              class="input"
              :class="{ 'input-error': fieldErrors.fecha_nacimiento }"
            />
            <small v-if="fieldErrors.fecha_nacimiento" class="field-error">
              {{ fieldErrors.fecha_nacimiento }}
            </small>
          </div>

          <div class="field col-6">
            <label class="field-label">Correo electrónico</label>
            <input
              v-model="form.correo"
              type="email"
              class="input"
              :class="{ 'input-error': fieldErrors.correo }"
              placeholder="correo@ejemplo.com"
            />
            <small v-if="fieldErrors.correo" class="field-error">
              {{ fieldErrors.correo }}
            </small>
          </div>

          <div class="field col-6">
            <label class="field-label">Teléfono</label>
            <input
              v-model="form.telefono"
              class="input"
              :class="{ 'input-error': fieldErrors.telefono }"
              placeholder="Ingrese el teléfono"
            />
            <small v-if="fieldErrors.telefono" class="field-error">
              {{ fieldErrors.telefono }}
            </small>
          </div>
        </div>
      </div>

      <div class="card">
        <div class="card-section-header">
          <div>
            <h2 class="card-title">Direcciones</h2>
            <p class="card-description">
              Agrega una o más direcciones y selecciona una como principal.
            </p>
          </div>

          <button type="button" class="btn btn-primary" @click="addDireccion">
            Agregar dirección
          </button>
        </div>

        <div v-if="fieldErrors.direcciones" class="alert alert-error">
          {{ fieldErrors.direcciones }}
        </div>

        <div
          v-for="(d, index) in form.direcciones"
          :key="index"
          class="address-card"
        >
          <div class="address-card-header">
            <div class="address-title">
              <span class="address-number">{{ index + 1 }}</span>
              <div>
                <strong>Dirección {{ index + 1 }}</strong>
                <div class="field-hint">
                  Completa la ubicación y define si será la principal.
                </div>
              </div>
            </div>

            <button
              type="button"
              class="btn btn-danger btn-sm"
              @click="removeDireccion(index)"
              :disabled="form.direcciones.length === 1"
            >
              Eliminar
            </button>
          </div>

          <div class="form-grid">
            <div class="field col-3">
              <label class="field-label">Provincia</label>
              <input
                v-model="d.provincia"
                placeholder="Provincia"
                class="input"
                :class="{ 'input-error': direccionErrors[index]?.provincia }"
              />
              <small v-if="direccionErrors[index]?.provincia" class="field-error">
                {{ direccionErrors[index].provincia }}
              </small>
            </div>

            <div class="field col-3">
              <label class="field-label">Cantón</label>
              <input
                v-model="d.canton"
                placeholder="Cantón"
                class="input"
                :class="{ 'input-error': direccionErrors[index]?.canton }"
              />
              <small v-if="direccionErrors[index]?.canton" class="field-error">
                {{ direccionErrors[index].canton }}
              </small>
            </div>

            <div class="field col-3">
              <label class="field-label">Distrito</label>
              <input
                v-model="d.distrito"
                placeholder="Distrito"
                class="input"
                :class="{ 'input-error': direccionErrors[index]?.distrito }"
              />
              <small v-if="direccionErrors[index]?.distrito" class="field-error">
                {{ direccionErrors[index].distrito }}
              </small>
            </div>

            <div class="field col-3">
              <label class="field-label">Tipo</label>
              <div class="radio-row">
                <input
                  type="radio"
                  :name="'principal'"
                  :checked="d.es_principal"
                  @change="setPrincipal(index)"
                />
                <span>Dirección principal</span>
              </div>
            </div>

            <div class="field col-12">
              <label class="field-label">Dirección exacta</label>
              <textarea
                v-model="d.direccion_exacta"
                placeholder="Ingrese la dirección exacta"
                :class="{ 'input-error': direccionErrors[index]?.direccion_exacta }"
              />
              <small v-if="direccionErrors[index]?.direccion_exacta" class="field-error">
                {{ direccionErrors[index].direccion_exacta }}
              </small>
            </div>
          </div>
        </div>
      </div>

      <div class="form-actions">
        <button type="button" class="btn btn-secondary" @click="goBack">
          Cancelar
        </button>
        <button class="btn btn-success" type="submit">
          Guardar persona
        </button>
      </div>
    </form>
  </div>
</template>

<script setup>
import { reactive, ref, nextTick } from 'vue'
import { useRouter } from 'vue-router'
import { createPersona } from '../services/personaService'

const router = useRouter()

const errorMessage = ref('')
const successMessage = ref('')
const fieldErrors = reactive({})
const direccionErrors = ref([])

const form = reactive({
  identificacion: '',
  nombre: '',
  apellidos: '',
  fecha_nacimiento: '',
  correo: '',
  telefono: '',
  direcciones: [
    {
      provincia: '',
      canton: '',
      distrito: '',
      direccion_exacta: '',
      es_principal: true
    }
  ]
})

const clearValidation = () => {
  errorMessage.value = ''
  successMessage.value = ''

  Object.keys(fieldErrors).forEach((key) => {
    delete fieldErrors[key]
  })

  direccionErrors.value = []
}

const scrollToFirstError = async () => {
  await nextTick()
  const firstError = document.querySelector('.input-error, .alert-error')
  if (firstError) {
    firstError.scrollIntoView({ behavior: 'smooth', block: 'center' })
  }
}

const addDireccion = () => {
  form.direcciones.push({
    provincia: '',
    canton: '',
    distrito: '',
    direccion_exacta: '',
    es_principal: false
  })
}

const removeDireccion = (index) => {
  if (form.direcciones.length === 1) return

  const wasPrincipal = form.direcciones[index].es_principal
  form.direcciones.splice(index, 1)

  if (wasPrincipal && form.direcciones.length > 0) {
    form.direcciones[0].es_principal = true
  }
}

const setPrincipal = (index) => {
  form.direcciones.forEach((d, i) => {
    d.es_principal = i === index
  })
}

const validate = () => {
  let valid = true
  direccionErrors.value = form.direcciones.map(() => ({}))

  if (!form.identificacion.trim()) {
    fieldErrors.identificacion = 'La identificación es requerida.'
    valid = false
  }

  if (!form.nombre.trim()) {
    fieldErrors.nombre = 'El nombre es requerido.'
    valid = false
  }

  if (!form.apellidos.trim()) {
    fieldErrors.apellidos = 'Los apellidos son requeridos.'
    valid = false
  }

  if (!form.fecha_nacimiento) {
    fieldErrors.fecha_nacimiento = 'La fecha de nacimiento es requerida.'
    valid = false
  }

  if (!form.correo.trim()) {
    fieldErrors.correo = 'El correo es requerido.'
    valid = false
  }

  if (!form.telefono.trim()) {
    fieldErrors.telefono = 'El teléfono es requerido.'
    valid = false
  }

  if (!form.direcciones.length) {
    fieldErrors.direcciones = 'Debe agregar al menos una dirección.'
    valid = false
  }

  form.direcciones.forEach((direccion, index) => {
    if (!direccion.provincia.trim()) {
      direccionErrors.value[index].provincia = 'La provincia es requerida.'
      valid = false
    }

    if (!direccion.canton.trim()) {
      direccionErrors.value[index].canton = 'El cantón es requerido.'
      valid = false
    }

    if (!direccion.distrito.trim()) {
      direccionErrors.value[index].distrito = 'El distrito es requerido.'
      valid = false
    }

    if (!direccion.direccion_exacta.trim()) {
      direccionErrors.value[index].direccion_exacta = 'La dirección exacta es requerida.'
      valid = false
    }
  })

  const principales = form.direcciones.filter(d => d.es_principal).length
  if (principales !== 1) {
    fieldErrors.direcciones = 'Debe existir una única dirección principal.'
    valid = false
  }

  return valid
}

const handleSubmit = async () => {
  clearValidation()

  const isValid = validate()
  if (!isValid) {
    errorMessage.value = 'Corrige los campos marcados para continuar.'
    await scrollToFirstError()
    return
  }

  try {
    await createPersona(form)
    successMessage.value = 'La persona fue creada correctamente.'
    setTimeout(() => router.push('/personas'), 900)
  } catch (error) {
    errorMessage.value =
      error?.response?.data?.message ||
      error?.response?.data ||
      'Ocurrió un error al crear la persona.'
    await scrollToFirstError()
  }
}

const goBack = () => {
  router.push('/personas')
}
</script>