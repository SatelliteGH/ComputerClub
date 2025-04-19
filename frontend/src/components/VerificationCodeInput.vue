<template>
  <div class="code-input">
    <input
      v-for="(digit, index) in codeDigits"
      :key="index"
      type="text"
      maxlength="1"
      class="digit-box"
      v-model="codeDigits[index]"
      @input="handleInput(index)"
      @keydown.backspace="handleBackspace(index)"
      @paste="handlePaste($event)"
      ref="digitRefs"
    />
  </div>
</template>

<script>
export default {
  name: 'VerificationCodeInput',
  props: ['modelValue'],
  data() {
    return {
      codeDigits: ['', '', '', '', '', ''],
    }
  },
  watch: {
    codeDigits: {
      handler(newVal) {
        this.$emit('update:modelValue', newVal.join(''));
      },
      deep: true,
    },
    modelValue(newVal) {
      if (newVal.length === 6) {
        this.codeDigits = newVal.split('');
      }
    },
  },
  methods: {
    handleInput(index) {
      const current = this.codeDigits[index];
      if (current.length > 1) {
        this.codeDigits[index] = current.slice(-1);
      }
      if (current && index < 5) {
        this.$refs.digitRefs[index + 1].focus();
      }
    },
    handleBackspace(index) {
      if (!this.codeDigits[index] && index > 0) {
        this.$refs.digitRefs[index - 1].focus();
      }
    },
    handlePaste(event) {
      const pastedText = event.clipboardData.getData('text');
      if (pastedText && pastedText.length === 6) {
        this.codeDigits = pastedText.split('');
        this.$emit('update:modelValue', pastedText);
      }
    }
  },
  mounted() {
    this.$refs.digitRefs[0].focus();
  }
}
</script>

<style scoped>
.code-input {
  display: flex;
  gap: 10px;
  justify-content: center;
}

.digit-box {
  width: 40px;
  height: 50px;
  text-align: center;
  font-size: 24px;
  border: 2px solid #ccc;
  border-radius: 8px;
  outline: none;
  transition: border-color 0.2s;
}

.digit-box:focus {
  border-color: #007bff;
}
</style>
