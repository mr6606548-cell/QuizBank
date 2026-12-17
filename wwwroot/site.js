const token = () => document.querySelector('[name=__RequestVerificationToken]').value;

// 1) Form validation
document.querySelectorAll('form.validate').forEach(f => f.addEventListener('submit', e => {
  let ok = true;
  f.querySelectorAll('input:not([type=hidden])').forEach(i => {
    const bad = !i.value.trim() || (i.type === 'email' && !i.validity.valid);
    i.classList.toggle('bad', bad);
    if (bad) ok = false;
  });
  if (!ok) { e.preventDefault(); alert('Please fill in the highlighted fields correctly.'); }
}));

// 2) Live search
document.getElementById('search')?.addEventListener('input', e => {
  const text = e.target.value.toLowerCase();
  document.querySelectorAll('.item').forEach(c => c.hidden = !c.textContent.toLowerCase().includes(text));
});

// 3) Delete without page refresh
document.querySelectorAll('.delete').forEach(b => b.addEventListener('click', async () => {
  if (!confirm('Delete this question?')) return;
  const res = await fetch('/Questions/Delete/' + b.dataset.id,
    { method: 'POST', headers: { RequestVerificationToken: token() } });
  if (res.ok) b.closest('.item').remove(); else alert('Delete failed. Refresh and try again.');
}));

// 4) Instant quiz result
document.getElementById('quiz')?.addEventListener('submit', async e => {
  e.preventDefault();
  const sets = [...e.target.querySelectorAll('fieldset')], answers = {};
  sets.forEach(s => { const c = s.querySelector(':checked'); if (c) answers[s.dataset.id] = +c.value; });
  const out = document.getElementById('result');
  if (Object.keys(answers).length < sets.length) { out.textContent = 'Answer every question first.'; return; }
  const res = await fetch('/Questions/Check', { method: 'POST',
    headers: { 'Content-Type': 'application/json', RequestVerificationToken: token() },
    body: JSON.stringify(answers) });
  if (!res.ok) { out.textContent = 'Could not check. Refresh and try again.'; return; }
  const data = await res.json();
  sets.forEach(s => s.querySelectorAll('input').forEach(i => {
    i.parentElement.className = +i.value === data.correct[s.dataset.id] ? 'right' : i.checked ? 'wrong' : '';
  }));
  out.textContent = `You got ${data.score} out of ${data.total}.`;
});
