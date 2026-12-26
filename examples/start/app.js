// Eigenes Verhalten der Seite. Die Bausteine verdrahtet c3/c3-ui.js selbst.
const items = [...document.querySelectorAll('[data-page]')];
items.forEach(item => item.addEventListener('click', () => {
  items.forEach(i => {
    i === item ? i.setAttribute('aria-current', 'page') : i.removeAttribute('aria-current');
    document.getElementById(i.dataset.page).hidden = i !== item;
  });
  C3.enter(document.getElementById(item.dataset.page));
}));
const name = document.getElementById('name'), error = document.getElementById('nameError');
const invalid = on => { on ? name.setAttribute('aria-invalid', 'true') : name.removeAttribute('aria-invalid'); error.hidden = !on; };
name.addEventListener('input', () => invalid(false));
document.getElementById('form').addEventListener('submit', e => {
  e.preventDefault();
  if (!name.value.trim()) { invalid(true); name.focus(); return; }
  C3.toast('success', 'Gespeichert', `${name.value.trim()} wurde angelegt.`);
  name.value = '';
});
