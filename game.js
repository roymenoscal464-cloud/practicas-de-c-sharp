(() => {
  const shuffle = (items) => {
    const copy = [...items];
    for (let i = copy.length - 1; i > 0; i--) {
      const j = Math.floor(Math.random() * (i + 1));
      [copy[i], copy[j]] = [copy[j], copy[i]];
    }
    return copy;
  };
  function pickQuestions(bank, history) {
    const seen = new Set(history.seen);
    const previous = new Set(history.last);
    const available = shuffle(bank.filter(q => !seen.has(q.id)));
    const remaining = new Map();
    for (const q of available) remaining.set(q.title, (remaining.get(q.title) || 0) + 1);
    const used = new Set();
    const topics = new Set();
    const chosen = [];
    function take(pool, count) {
      const ranked = [...pool].sort((a, b) =>
        (remaining.get(b.title) || 0) - (remaining.get(a.title) || 0) ||
        Number(previous.has(a.title)) - Number(previous.has(b.title)));
      for (const uniqueTopic of [true, false]) {
        for (const q of ranked) {
          if (count === 0) return;
          if (used.has(q.id) || (uniqueTopic && topics.has(q.title))) continue;
          chosen.push(q);
          used.add(q.id);
          topics.add(q.title);
          count--;
        }
      }
    }
    take(available.filter(q => q.type === 'Salida'), 6);
    take(available.filter(q => q.type !== 'Salida'), 4);
    take(available, 10 - chosen.length);

    if (chosen.length < 10) {
      const leftovers = chosen.map(q => q.id);
      history.seen = leftovers;
      take(shuffle(bank.filter(q => seen.has(q.id))), 10 - chosen.length);
    }
    const cards = shuffle(chosen);
    history.seen = [...new Set([...history.seen, ...cards.map(q => q.id)])];
    history.last = cards.map(q => q.title);
    return cards;
  }
  const makeRound = (bank, history = {seen:[], last:[]}) => {
    const chosen = pickQuestions(bank, history);

    return {cards: chosen.map(q => ({...q, choices:shuffle(q.choices), tries:0, solved:false})),
      queue:chosen.map((_, i) => i), half:true, life:true, armed:false, attempts:0, first:0, solved:0};
  };
  function grade(round, answered) {
    const card = round.cards[round.queue[0]];
    if (!card || !card.choices.includes(answered)) return null;
    card.tries++;
    round.attempts++;
    const correct = card.answer === answered;
    const saved = !correct && round.armed && round.life;
    if (correct) {
      card.solved = true;
      round.solved++;
      if (card.tries === 1) round.first++;
    }
    if (saved) {
      round.life = false;
      round.armed = false;
    }
    return {correct, saved};
  }
  function advance(round, result) {
    if (result.saved) return;
    const i = round.queue.shift();
    if (!result.correct) round.queue.push(i);
  }
  globalThis.quizEngine = {makeRound, grade, advance};
  if (typeof document === 'undefined') return;
  const $ = id => document.getElementById(id);
  const colors = [['Menta','#8cf0c4'],['Coral','#ffac91'],['Violeta','#c4b1ff'],['Dorado','#ffe392']];
  const avatar = '<span class="explorer" aria-hidden="true"></span>';
  const escape = value => String(value).replace(/&/g,'&amp;').replace(/</g,'&lt;').replace(/>/g,'&gt;').replace(/"/g,'&quot;');
  const syntax = /("(?:[^"\\]|\\.)*"|\/\/.*$|\/\*.*?\*\/|\b(?:int|double|bool|string|if|else|while|for|do|switch|case|default|continue|break|Console|Convert|true|false)\b|\b\d+(?:\.\d+)?\b)/g;
  const editor = code => code.split('\n').map((line, i) => {
    let last = 0, markup = '';
    for (const match of line.matchAll(syntax)) {
      const [token] = match;
      const kind = token.startsWith('"') ? 'string' : token.startsWith('/') ? 'comment' : /^\d/.test(token) ? 'number' : 'keyword';
      markup += escape(line.slice(last, match.index)) + '<span class="'+kind+'">'+escape(token)+'</span>';
      last = match.index + token.length;
    }
    return '<span class="line"><span class="num" aria-hidden="true">'+(i+1)+'</span>'+markup+escape(line.slice(last))+'</span>';
  }).join('');
  let round, selected, hidden, result, tried;
  $('avatarIcon').innerHTML = avatar;
  let savedColor;
  try { savedColor = localStorage.getItem('ruta-avatar'); } catch {}
  function setAvatar(color) {
    document.documentElement.style.setProperty('--avatar', color);
    [...$('avatarChoices').children].forEach(button => button.setAttribute('aria-pressed', String(button.dataset.color === color)));
    try { localStorage.setItem('ruta-avatar', color); } catch {}
  }
  colors.forEach(([name,color]) => {
    const button = document.createElement('button');
    button.type = 'button';
    button.dataset.color = color;
    button.innerHTML = avatar + ' ' + name;
    button.style.setProperty('--avatar', color);
    button.onclick = () => setAvatar(color);
    $('avatarChoices').append(button);
  });
  setAvatar(colors.some(([,color]) => color === savedColor) ? savedColor : colors[0][1]);
  $('avatarButton').onclick = () => $('avatars').showModal();
  $('bankCount').textContent = questionBank.length.toLocaleString('es-EC');
  const cardNow = () => round.cards[round.queue[0]];
  function updateMap() {
    $('mapScore').textContent = round.solved + ' / 10 superados';
    $('trail').innerHTML = round.cards.map((card,i) => {
      const active = round.queue[0] === i && !card.solved;
      const status = card.solved ? 'Superado' : card.tries ? 'Para repasar' : 'Pendiente';
      return '<li class="'+(card.solved ? 'clear' : card.tries ? 'retry' : '')+(active ? ' next' : '')+
        '" aria-label="Reto '+(i+1)+': '+status+'"'+(active ? ' aria-current="step"' : '')+'>'+(card.solved ? '✓' : active ? avatar : i+1)+'</li>';
    }).join('');
    $('half').disabled = !round.half || !!result || !cardNow();
    $('life').disabled = !round.life || !!result || !cardNow();
    $('life').setAttribute('aria-pressed', String(round.armed));
    $('halfCount').textContent = +round.half;
    $('lifeCount').textContent = round.armed ? '✓' : +round.life;
    $('powerNote').textContent = round.armed ? 'Vida activa. Se gasta cuando falles.' : hidden?.size ? '50/50 aplicado a este reto.' : '';
  }
  function speak(message, movement) {
    $('codyText').textContent = message;
    const bot = $('cody');
    bot.className='bot';
    if (movement) {
      void bot.offsetWidth;
      bot.classList.add(movement);
    }
  }
  function show() {
    updateMap();
    const card = cardNow();
    if (!card) return finish();
    const index = round.queue[0];
    const feedback = result ? '<div id="feedback" tabindex="-1" class="feedback '+(result.correct?'':'wrong')+'"><h3>'+
      (result.correct ? '¡Respuesta correcta!' : 'Respuesta incorrecta')+'</h3><p>'+
      escape(result.correct ? card.explanation : result.saved ? 'Tu vida extra te permite intentarlo de inmediato.' :
        'Este reto volverá después de los demás pendientes. Si es el último, podrás repetirlo enseguida.')+'</p></div>' : '';
    $('panel').innerHTML = '<span class="badge">'+escape(card.type+' · '+card.topic)+'</span><span class="counter">'+
      (card.tries && !result ? 'Repaso · ' : '')+'Reto '+(index+1)+' de 10</span><h2 id="questionTitle" tabindex="-1">'+escape(card.title)+
      '</h2><p>'+escape(card.prompt)+'</p><div class="editor"><header>Programa.cs</header><pre><code>'+editor(card.code)+'</code></pre></div>'+
      '<div class="options" role="group" aria-label="Opciones">'+card.choices.map((option,i) => {
        const cls = hidden.has(i) ? 'cut' : tried.has(i) || (result && selected === i && !result.correct) ? 'bad' :
          result && selected === i ? 'good' : selected === i ? 'selected' : '';
        return '<button class="option '+cls+'" data-answer="'+i+'" aria-pressed="'+(selected===i)+'"'+(result||hidden.has(i)||tried.has(i)?' disabled':'')+
          '><span class="letter">'+String.fromCharCode(65+i)+'</span><span>'+escape(option)+'</span></button>';
      }).join('')+'</div>'+feedback+'<div class="actions"><button class="primary" id="action"'+
      (!result && selected===null ? ' disabled' : '')+'>'+(result ? result.saved ? 'Volver a intentar' : round.solved===10 ? 'Ver resultados' : 'Continuar' : 'Comprobar respuesta')+'</button></div>';
    $('panel').querySelectorAll('[data-answer]').forEach(button => button.onclick = () => {
      selected = Number(button.dataset.answer);
      show();
      $('panel').querySelector('[data-answer="'+selected+'"]').focus({preventScroll:true});
    });
    $('action').onclick = () => {
      if (result) {
        if (result.saved) { tried.add(selected); selected=null; result=null; }
        else { advance(round,result); resetCard(); }
        show();
        ($('questionTitle') || $('resultTitle')).focus();
        return;
      }
      if (selected === null) return;
      result = grade(round, card.choices[selected]);
      speak(result.correct ? '¡Bien hecho! Ya estás un paso más cerca de la cima.' :
        result.saved ? '¡La vida extra te da otro intento!' : 'Ánimo. Lee el código con calma cuando vuelva a salir.',result.correct?'celebrate':'oops');
      show();
      $('feedback').focus({preventScroll:true});
    };
  }
  function resetCard() { selected=null; hidden=new Set(); tried=new Set(); result=null; }
  $('half').onclick = () => {
    if ($('half').disabled) return;
    const card=cardNow();
    hidden = new Set(shuffle(card.choices.map((opt,i) => i).filter(i => card.choices[i]!==card.answer)).slice(0,2));
    round.half=false;
    if (hidden.has(selected)) selected=null;
    show();
    ($('panel').querySelector('.option:not(:disabled)') || $('questionTitle')).focus({preventScroll:true});
  };
  $('life').onclick = () => {
    round.armed = !round.armed;
    updateMap();
  };
  function finish() {
    const pct = 10*round.first;
    const accuracy = Math.round(100*round.solved/round.attempts);
    speak('¡Llegaste a la cima! Superaste los diez retos.', 'celebrate');
    $('panel').innerHTML='<div class="results"><span class="badge">Ruta completada</span><h2 id="resultTitle" tabindex="-1">¡Llegaste a la cima!</h2>'+
      '<div class="result-chart" role="img" aria-label="'+pct+' por ciento de aciertos al primer intento" style="--pct:'+pct+'%"><strong>'+pct+'%</strong></div>'+
      '<dl><dt>Aciertos al primer intento</dt><dd>'+round.first+' / 10</dd><dt>Retos superados</dt><dd>10 / 10</dd>'+
      '<dt>Precisión en todos los intentos</dt><dd>'+accuracy+'%</dd><dt>Intentos totales</dt><dd>'+round.attempts+'</dd></dl>'+
      '<div class="actions"><button class="primary" id="again">Jugar otra ruta</button></div></div>';
    $('again').onclick = () => { start(); $('questionTitle').focus(); };
  }
  function start() {
    let history = {seen:[], last:[]};
    try {
      const saved = JSON.parse(localStorage.getItem('ruta-practice-6144'));
      if (Array.isArray(saved?.seen) && Array.isArray(saved?.last)) history = saved;
    } catch {}
    round = makeRound(questionBank, history);
    try { localStorage.setItem('ruta-practice-6144', JSON.stringify(history)); } catch {}
    resetCard();
    speak('Lee el programa y piensa qué hará antes de contestar.');
    show();
  }
  start();
})();



