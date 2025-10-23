const text = "Don't adventures ever have an end? I suppose not. Someone else always has to carry on the story.";
const cursor = document.getElementById('cursor');

let missedkeys = [];

const container = document.getElementsByClassName('typing-container')[0];
text.split('').forEach(ch => {
  const span = document.createElement('span');
  span.textContent = ch;
  span.classList.add('char');
  container.appendChild(span);
});

let currentIndex = 0;


function updateCursor() {
  const chars = container.querySelectorAll('.char');
  const target = chars[currentIndex];

  if (target) {
    // Get the on-screen rectangle of the current character
    const rect = target.getBoundingClientRect();
    const containerRect = container.getBoundingClientRect();

    // Set cursor position relative to container
    cursor.style.left = `${rect.left - containerRect.left}px`;
    cursor.style.top = `${rect.top - containerRect.top}px`;
  } else {
    // If we're at the end of the text, place cursor at the end
    const last = chars[chars.length - 1];
    const rect = last.getBoundingClientRect();
    const containerRect = container.getBoundingClientRect();

    cursor.style.left = `${rect.right - containerRect.left}px`;
    cursor.style.top = `${rect.top - containerRect.top}px`;
  }
}

// Initialize cursor position
updateCursor();

container.addEventListener('click', () => container.focus());

document.addEventListener('keydown', (e) => {
  if (document.activeElement !== container) return;

  const chars = container.querySelectorAll('.char');
  if (currentIndex >= chars.length && e.key !== 'Backspace') return;

  if (e.key.length === 1) {
    const expected = text[currentIndex];
    const span = chars[currentIndex];

    if (e.key === expected) {
      span.classList.remove('wrong');
      span.classList.add('correct');
    } else {
      span.classList.remove('correct');
      span.classList.add('wrong');
      missedkeys.push(expected);
    }

    currentIndex++;
    updateCursor(); // 🧩 move cursor after typing
  } else if (e.key === 'Backspace' && currentIndex > 0) {
    currentIndex--;
    const prev = chars[currentIndex];
    prev.classList.remove('correct', 'wrong');
    updateCursor(); // 🧩 move cursor after backspace
  }

});

/* 🧩 Ensures cursor stays positioned correctly if window resizes */
window.addEventListener('resize', updateCursor);



// missed keys tracks all keys missed regardless of if they were fixed
// console.log(missedkeys);
//
// this one just tracks all that were wrong and not corrected
// console.log(document.getElementsByClassName('wrong'));