# EAU Guidelines on Urological Infections 2025

## Metadatos

- Título en BD: `EAU Guidelines on Urological Infections 2025`
- Fecha usada en script: `2025-03-01`
- Nivel de evidencia en `guias_clinicas`: `Mixto`
- Archivo fuente: `EAU-Guidelines-on-Urological-infections-2025_2025-05-24-110339_pxmf.pdf`
- Hallazgos preparados: `23`
- Recomendaciones preparadas: `106`

## Hallazgos y recomendaciones

### Bacteriuria asintomática (ABU / asymptomatic bacteriuria)

- Clave interna: `abu_management`
- Descripción: Tamizaje y tratamiento de bacteriuria asintomática: escenarios en los que no se debe tratar, embarazo y procedimientos urológicos que lesionan la mucosa.
- Fuente: EAU 2025, sección 3.3.7, pág. 15.
- Evidencia resumida: La guía resume que tratar la ABU no aporta beneficio en la mayoría de grupos sin indicación específica, puede ser perjudicial en ITU recurrente y sí es útil antes de procedimientos urológicos que lesionan mucosa y en embarazo.

- **ABU - no tamizar ni tratar en la mayoría de escenarios**
  Texto: No realizar tamizaje ni tratamiento de bacteriuria asintomática en mujeres sin factores de riesgo, diabetes bien controlada, mujeres posmenopáusicas, pacientes institucionalizados, pacientes con vías urinarias disfuncionales o reconstruidas, receptores de trasplante renal, candidatos a artroplastia y pacientes con ITU recurrente.
  Prioridad SQL/regla: `1`
- **ABU - no tamizar ni tratar antes de cirugía cardiovascular**
  Texto: No realizar tamizaje ni tratamiento de bacteriuria asintomática antes de cirugía cardiovascular.
  Prioridad SQL/regla: `2`
- **ABU - tamizar y tratar antes de procedimientos urológicos con lesión mucosa**
  Texto: Tamizar y tratar bacteriuria asintomática antes de procedimientos urológicos que lesionen la mucosa.
  Prioridad SQL/regla: `1`
- **ABU - tamizaje y tratamiento en embarazo**
  Texto: Tamizar y tratar bacteriuria asintomática en embarazadas con un esquema corto estándar o con fosfomicina trometamol en dosis única, según el contexto clínico.
  Prioridad SQL/regla: `2`

### Cistitis aguda (acute cystitis) - diagnóstico

- Clave interna: `cystitis_dx`
- Descripción: Diagnóstico clínico y de laboratorio de cistitis aguda sin signos sistémicos.
- Fuente: EAU 2025, sección 3.4.3.4, pág. 16.
- Evidencia resumida: El diagnóstico puede basarse en síntomas urinarios bajos y ausencia de flujo vaginal; el dipstick y el cultivo se reservan según el contexto clínico.

- **Cistitis aguda - diagnóstico clínico básico**
  Texto: Diagnosticar cistitis en mujeres sin otros factores de riesgo de ITU sistémica a partir de una historia focalizada de síntomas urinarios bajos (disuria, frecuencia y urgencia) y ausencia de flujo vaginal.
  Prioridad SQL/regla: `1`
- **Cistitis aguda - uso de tira reactiva**
  Texto: Utilizar tira reactiva urinaria como apoyo diagnóstico en la cistitis aguda.
  Prioridad SQL/regla: `2`
- **Cistitis aguda - cuándo pedir urocultivo**
  Texto: Solicitar urocultivo si se sospecha pielonefritis aguda, si los síntomas no resuelven o reaparecen en las cuatro semanas posteriores al tratamiento, si la paciente presenta síntomas atípicos o si está embarazada.
  Prioridad SQL/regla: `1`

### Cistitis aguda - manejo no antibiótico

- Clave interna: `cystitis_non_antibiotic`
- Descripción: Estrategias ahorradoras de antibióticos y nutracéuticos para cistitis aguda y recurrencias.
- Fuente: EAU 2025, sección 3.4.4.1.4, pág. 19.
- Evidencia resumida: La guía reporta evidencia para algunas combinaciones nutracéuticas, pero insiste en informar al paciente sobre la heterogeneidad de la evidencia.

- **Cistitis - informar sobre estrategias ahorradoras de antibióticos**
  Texto: Aconsejar a las pacientes sobre estrategias ahorradoras de antibióticos para el tratamiento y la prevención de cistitis aguda y recurrente, explicando con claridad el nivel de evidencia de cada opción.
  Prioridad SQL/regla: `1`
- **Cistitis - combinaciones nutracéuticas con posible utilidad**
  Texto: Puede considerarse el uso de combinaciones de xyloglucano, hibisco y propóleo, o de Centaurii herba, Levistici radix y Rosmarini folium, para reducir recurrencias y consumo de antibióticos, sabiendo que la recomendación es débil.
  Prioridad SQL/regla: `2`

### Cistitis aguda - tratamiento antibiótico

- Clave interna: `cystitis_antibiotic`
- Descripción: Tratamiento antimicrobiano de primera línea, alternativas, consideraciones en hombres, embarazo e insuficiencia renal.
- Fuente: EAU 2025, secciones 3.4.4.2 a 3.4.4.5, págs. 19-21.
- Evidencia resumida: La guía prioriza fosfomicina, pivmecillinam y nitrofurantoína, y desalienta aminopenicilinas y fluoroquinolonas para cistitis simple.

- **Cistitis - antibióticos de primera línea en mujeres**
  Texto: Prescribir fosfomicina trometamol 3 g dosis única, pivmecillinam 400 mg tres veces al día durante 3-5 días, o nitrofurantoína 100 mg dos veces al día durante 5 días como tratamiento de primera línea para cistitis en mujeres.
  Prioridad SQL/regla: `1`
- **Cistitis - terapia no antibiótica como alternativa en pacientes no geriátricas**
  Texto: En pacientes no geriátricas puede considerarse terapia no antibiótica como alternativa al antibiótico, siempre mediante decisión compartida y aceptando una posible mayor carga sintomática.
  Prioridad SQL/regla: `1`
- **Cistitis - evitar aminopenicilinas y fluoroquinolonas**
  Texto: No utilizar aminopenicilinas ni fluoroquinolonas para tratar cistitis no complicada.
  Prioridad SQL/regla: `1`
- **Cistitis - consideraciones en hombres, embarazo e insuficiencia renal**
  Texto: En hombres, tratar al menos siete días y preferir trimetoprim-sulfametoxazol o una fluoroquinolona guiada por susceptibilidad; en embarazo pueden considerarse penicilinas, cefalosporinas, fosfomicina y nitrofurantoína con restricciones por trimestre; en insuficiencia renal evitar nitrofurantoína si eGFR < 30 mL/min/1.73m2 y ajustar esquemas si la TFG es < 20 mL/min.
  Prioridad SQL/regla: `2`
- **Cistitis - alternativas condicionadas por susceptibilidad local**
  Texto: Trimetoprim o trimetoprim-sulfametoxazol solo deberían usarse como alternativas de primera elección cuando la resistencia local de E. coli sea menor del 20%.
  Prioridad SQL/regla: `2`

### Cistitis recurrente (recurrent cystitis)

- Clave interna: `recurrent_cystitis`
- Descripción: Diagnóstico, profilaxis no antibiótica y antibiótica, y autocuidado en cistitis recurrente.
- Fuente: EAU 2025, sección 3.5.4, págs. 24-25.
- Evidencia resumida: La tabla resumen integra medidas diagnósticas, hidratación, estrógenos vaginales, inmunoprofilaxis, probióticos, arándanos, D-manosa, metenamina, GAG intravesical y profilaxis antibiótica.

- **Cistitis recurrente - confirmar con urocultivo**
  Texto: Diagnosticar la cistitis recurrente mediante urocultivo.
  Prioridad SQL/regla: `1`
- **Cistitis recurrente - evitar estudio extenso rutinario**
  Texto: No realizar un estudio extenso rutinario como cistoscopia o ecografía abdominal completa en mujeres menores de 40 años con cistitis recurrente y sin factores de riesgo.
  Prioridad SQL/regla: `2`
- **Cistitis recurrente - aumento de ingesta hídrica**
  Texto: Aconsejar a las mujeres premenopáusicas aumentar la ingesta de líquidos porque puede reducir el riesgo de recurrencia.
  Prioridad SQL/regla: `2`
- **Cistitis recurrente - estrógeno vaginal posmenopausia**
  Texto: Usar reemplazo vaginal con estrógenos en mujeres posmenopáusicas para prevenir cistitis recurrente.
  Prioridad SQL/regla: `1`
- **Cistitis recurrente - inmunoprofilaxis solo en contextos regulados**
  Texto: Considerar inmunoprofilaxis para reducir recurrencias únicamente en el contexto de ensayos clínicos bien regulados.
  Prioridad SQL/regla: `2`
- **Cistitis recurrente - probióticos, arándano y D-manosa con información clara de evidencia**
  Texto: Aconsejar probióticos con cepas de eficacia demostrada para restauración de flora vaginal y considerar arándano o D-manosa para prevenir recurrencias, informando que la evidencia es débil o contradictoria.
  Prioridad SQL/regla: `2`
- **Cistitis recurrente - metenamina hipurato**
  Texto: Usar metenamina hipurato para reducir episodios de cistitis recurrente en mujeres sin anomalías del tracto urinario.
  Prioridad SQL/regla: `1`
- **Cistitis recurrente - instilaciones endovesicales de ácido hialurónico**
  Texto: Usar instilaciones endovesicales de ácido hialurónico o de ácido hialurónico más condroitín sulfato cuando hayan fracasado medidas menos invasivas, explicando que aún se requieren más estudios.
  Prioridad SQL/regla: `2`
- **Cistitis recurrente - profilaxis antibiótica continua o poscoital**
  Texto: Usar profilaxis antimicrobiana continua o poscoital cuando hayan fallado las intervenciones no antimicrobianas, tras asesorar sobre efectos adversos y patrones locales de resistencia.
  Prioridad SQL/regla: `1`
- **Cistitis recurrente - autotratamiento corto en pacientes seleccionadas**
  Texto: En pacientes con buena adherencia, considerar el autotratamiento de corta duración con antimicrobianos.
  Prioridad SQL/regla: `1`

### Pielonefritis (pyelonephritis) - diagnóstico

- Clave interna: `pyelo_dx`
- Descripción: Diagnóstico de pielonefritis con uroanálisis, cultivo e imágenes para descartar complicaciones urológicas urgentes.
- Fuente: EAU 2025, sección 3.6.2, pág. 26.
- Evidencia resumida: La guía enfatiza uroanálisis, cultivo con antibiograma e imagen del tracto urinario para descartar obstrucción y otras complicaciones.

- **Pielonefritis - uroanálisis de rutina**
  Texto: Realizar uroanálisis, incluida la valoración de leucocitos, eritrocitos y nitritos, para el diagnóstico rutinario de pielonefritis.
  Prioridad SQL/regla: `1`
- **Pielonefritis - urocultivo y antibiograma**
  Texto: Realizar urocultivo y prueba de susceptibilidad antimicrobiana en pacientes con pielonefritis.
  Prioridad SQL/regla: `1`
- **Pielonefritis - imágenes del tracto urinario**
  Texto: Realizar imágenes del tracto urinario para excluir trastornos urológicos urgentes y complicaciones.
  Prioridad SQL/regla: `1`

### Pielonefritis (pyelonephritis) - tratamiento

- Clave interna: `pyelo_tx`
- Descripción: Tratamiento ambulatorio y hospitalario de pielonefritis y transición de terapia IV a oral.
- Fuente: EAU 2025, sección 3.6.3.3, pág. 27.
- Evidencia resumida: Se recomiendan fluoroquinolonas de curso corto en ambulatorio, antibióticos IV iniciales en hospitalizados y evitar nitrofurantoína, fosfomicina oral y pivmecillinam.

- **Pielonefritis - tratamiento ambulatorio de primera línea**
  Texto: Tratar a los pacientes con pielonefritis que no requieren hospitalización con fluoroquinolonas de curso corto como primera línea, según resistencia local.
  Prioridad SQL/regla: `1`
- **Pielonefritis - tratamiento hospitalario inicial intravenoso**
  Texto: Tratar inicialmente con un régimen antimicrobiano intravenoso a los pacientes con pielonefritis que requieren hospitalización.
  Prioridad SQL/regla: `1`
- **Pielonefritis - cambio de intravenoso a oral**
  Texto: Cambiar a tratamiento antimicrobiano oral a los pacientes que mejoran clínicamente tras terapia parenteral y toleran líquidos por vía oral.
  Prioridad SQL/regla: `1`
- **Pielonefritis - antibióticos a evitar**
  Texto: No usar nitrofurantoína, fosfomicina oral ni pivmecillinam para tratar pielonefritis.
  Prioridad SQL/regla: `1`

### Infección urinaria sistémica (systemic UTI)

- Clave interna: `systemic_uti`
- Descripción: Antibioterapia empírica intravenosa, cobertura de BLEE, manejo de factores complicantes y seguimiento.
- Fuente: EAU 2025, sección 3.7.4, pág. 31.
- Evidencia resumida: La guía resume esquemas empíricos IV, restricciones para ciprofloxacino, necesidad de cubrir BLEE cuando el riesgo es alto y manejo de anomalías urológicas.

- **ITU sistémica - opciones empíricas intravenosas**
  Texto: Usar como tratamiento empírico intravenoso amoxicilina más aminoglucósido, cefalosporina de segunda generación más aminoglucósido, o cefalosporina de tercera generación.
  Prioridad SQL/regla: `1`
- **ITU sistémica - cuándo puede usarse ciprofloxacino**
  Texto: Usar ciprofloxacino solo si la resistencia local es menor del 10%, el paciente tiene contraindicaciones para cefalosporinas de tercera generación o aminoglucósidos, o existe hipersensibilidad a beta-lactámicos.
  Prioridad SQL/regla: `1`
- **ITU sistémica - cuándo no usar fluoroquinolonas empíricas**
  Texto: No usar ciprofloxacino ni otras fluoroquinolonas como tratamiento empírico en pacientes procedentes de servicios de urología o que hayan usado fluoroquinolonas en los últimos seis meses.
  Prioridad SQL/regla: `1`
- **ITU sistémica - corregir factores urológicos subyacentes**
  Texto: Manejar cualquier anomalía urológica y/o factor complicante subyacente junto con la antibioterapia.
  Prioridad SQL/regla: `1`
- **ITU sistémica - duración y reevaluación**
  Texto: Usar como referencia 5-7 días con fluoroquinolonas, 7-10 días con trimetoprim-sulfametoxazol o beta-lactámicos, reevaluar a las 48-72 horas si la respuesta es lenta y considerar que en hombres siete días pueden ser inferiores a catorce días.
  Prioridad SQL/regla: `2`

### ITU asociada a catéter (CA-UTI) - diagnóstico

- Clave interna: `cauti_dx`
- Descripción: Diagnóstico de CA-UTI y criterios para no sobreinterpretar piuria ni orina turbia/maloliente.
- Fuente: EAU 2025, sección 3.8.3.3, pág. 32.
- Evidencia resumida: La guía distingue CA-UTI de bacteriuria asociada a catéter y desaconseja usar piuria u olor/turbidez como criterio aislado.

- **CA-UTI - no urocultivo rutinario en asintomáticos**
  Texto: No realizar urocultivo rutinario en pacientes cateterizados asintomáticos.
  Prioridad SQL/regla: `1`
- **CA-UTI - la piuria no define infección por sí sola**
  Texto: No utilizar la piuria como único indicador de ITU asociada a catéter.
  Prioridad SQL/regla: `1`
- **CA-UTI - no usar olor o turbidez como criterio aislado**
  Texto: No usar la presencia o ausencia de orina turbia o maloliente como criterio aislado para diferenciar bacteriuria asintomática de ITU asociada a catéter.
  Prioridad SQL/regla: `1`

### ITU asociada a catéter (CA-UTI) - manejo y prevención

- Clave interna: `cauti_management`
- Descripción: Tratamiento, retirada o recambio de catéter, profilaxis y prevención de CA-UTI.
- Fuente: EAU 2025, sección 3.8.4.8, págs. 34-35.
- Evidencia resumida: La guía prioriza minimizar la cateterización, no tratar CA-ASB en general, cambiar/retirar el catéter antes del tratamiento y evitar profilaxis antibiótica rutinaria.

- **CA-UTI - tratar las infecciones sintomáticas según ITU localizada o sistémica**
  Texto: Tratar la ITU asociada a catéter sintomática según las recomendaciones para ITU localizada o sistémica.
  Prioridad SQL/regla: `1`
- **CA-UTI - cultivo antes de iniciar antibióticos**
  Texto: Tomar urocultivo antes de iniciar tratamiento antimicrobiano en pacientes cateterizados o inmediatamente después de retirar/cambiar el catéter.
  Prioridad SQL/regla: `1`
- **CA-UTI - no tratar CA-ASB salvo antes de intervenciones traumáticas**
  Texto: No tratar la bacteriuria asintomática asociada a catéter de forma general; tratarla antes de intervenciones traumáticas de la vía urinaria como RTU de próstata.
  Prioridad SQL/regla: `1`
- **CA-UTI - retirar o cambiar el catéter antes del tratamiento**
  Texto: Reemplazar o retirar el catéter permanente antes de iniciar el tratamiento antimicrobiano si todavía está indicado.
  Prioridad SQL/regla: `1`
- **CA-UTI - no usar antisépticos o antimicrobianos tópicos**
  Texto: No aplicar antisépticos ni antimicrobianos tópicos sobre el catéter, la uretra o el meato.
  Prioridad SQL/regla: `1`
- **CA-UTI - evitar profilaxis antimicrobiana rutinaria**
  Texto: No usar antimicrobianos profilácticos de rutina para prevenir ITU asociada a catéter, ni tras retirada de sonda uretral ni en autosondaje intermitente, salvo indicación clínica muy específica.
  Prioridad SQL/regla: `1`
- **CA-UTI - minimizar duración y favorecer catéteres hidrofílicos**
  Texto: Mantener la duración de la cateterización al mínimo necesario y usar catéteres con recubrimiento hidrofílico cuando se busque reducir CA-UTI.
  Prioridad SQL/regla: `1`

### Urosepsis

- Clave interna: `urosepsis`
- Descripción: Reconocimiento, cultivos, antibióticos en la primera hora, control del foco y soporte vital.
- Fuente: EAU 2025, sección 3.9.5.3, pág. 38.
- Evidencia resumida: La guía resume la necesidad de qSOFA, cultivos previos, antibióticos de amplio espectro en la primera hora, control del foco y medidas inmediatas de soporte vital.

- **Urosepsis - evaluación inicial con qSOFA**
  Texto: Aplicar la puntuación quickSOFA para identificar pacientes con posible sepsis.
  Prioridad SQL/regla: `1`
- **Urosepsis - cultivos antes del antibiótico**
  Texto: Tomar urocultivo y dos juegos de hemocultivos antes de iniciar el tratamiento antimicrobiano.
  Prioridad SQL/regla: `1`
- **Urosepsis - antibiótico parenteral de amplio espectro en la primera hora**
  Texto: Administrar antimicrobianos parenterales de amplio espectro y a dosis altas dentro de la primera hora tras la sospecha clínica de sepsis.
  Prioridad SQL/regla: `1`
- **Urosepsis - ajustar tratamiento a cultivos**
  Texto: Adaptar la terapia empírica inicial según los resultados microbiológicos cuando estén disponibles.
  Prioridad SQL/regla: `1`
- **Urosepsis - control del foco**
  Texto: Iniciar control del foco incluyendo retirada de cuerpos extraños, descompresión de obstrucción y drenaje de abscesos urinarios.
  Prioridad SQL/regla: `1`
- **Urosepsis - soporte vital inmediato**
  Texto: Proporcionar de inmediato medidas adecuadas de soporte vital.
  Prioridad SQL/regla: `1`

### Uretritis (urethritis)

- Clave interna: `urethritis`
- Descripción: Diagnóstico microbiológico y tratamiento dirigido de uretritis gonocócica y no gonocócica.
- Fuente: EAU 2025, sección 3.10.7, pág. 42.
- Evidencia resumida: La guía prioriza Gram, NAAT, cultivo para gonorrea y tratamiento dirigido según resistencia local y el patógeno identificado.

- **Uretritis - Gram o frotis uretral para orientación inicial**
  Texto: Realizar tinción de Gram del exudado uretral o frotis uretral para el diagnóstico preliminar de uretritis gonocócica.
  Prioridad SQL/regla: `1`
- **Uretritis - NAAT previo al tratamiento empírico**
  Texto: Realizar una prueba de amplificación de ácidos nucleicos validada en orina de primer chorro o frotis uretral antes del tratamiento empírico para diagnosticar infecciones por Chlamydia y gonococo.
  Prioridad SQL/regla: `1`
- **Uretritis - retrasar tratamiento si los síntomas son leves y es posible esperar NAAT**
  Texto: Si es posible, retrasar el tratamiento hasta disponer del resultado del NAAT en pacientes con síntomas leves, para guiar mejor la elección del antibiótico.
  Prioridad SQL/regla: `1`
- **Uretritis - cultivo uretral si NAAT de gonorrea es positivo**
  Texto: Realizar cultivo de exudado uretral antes de iniciar tratamiento en pacientes con NAAT positivo para gonorrea, con el fin de conocer el perfil de resistencia.
  Prioridad SQL/regla: `1`
- **Uretritis - tratar según patógeno y resistencias locales, incluyendo parejas**
  Texto: Usar tratamiento dirigido por patógeno y datos locales de resistencia. Tratar también a las parejas sexuales manteniendo la confidencialidad del paciente.
  Prioridad SQL/regla: `1`
- **Uretritis - regímenes sugeridos**
  Texto: Para uretritis gonocócica usar ceftriaxona 1-2 g IM/IV dosis única más doxiciclina 100 mg VO cada 12 horas durante 7 días; si hay alergia a doxiciclina, considerar azitromicina en pauta de 4 días. Para uretritis no gonocócica usar doxiciclina 100 mg VO cada 12 horas durante 7 días; azitromicina en pauta de 4 días es alternativa.
  Prioridad SQL/regla: `2`

### Prostatitis bacteriana - diagnóstico

- Clave interna: `prostatitis_dx`
- Descripción: Diagnóstico de prostatitis bacteriana aguda y crónica, pruebas recomendadas y pruebas a evitar.
- Fuente: EAU 2025, sección 3.11.4.8, pág. 46.
- Evidencia resumida: La guía resume el uso de tirilla, cultivo, hemograma, hemocultivos, pruebas de Meares-Stamey y la evitación de masaje prostático, PSA y estudio aislado de eyaculado.

- **Prostatitis - no realizar masaje prostático en forma aguda**
  Texto: No realizar masaje prostático en prostatitis bacteriana aguda.
  Prioridad SQL/regla: `1`
- **Prostatitis - pruebas básicas en prostatitis bacteriana aguda**
  Texto: En sospecha de prostatitis bacteriana aguda, realizar tirilla de orina para nitritos y leucocitos, urocultivo, hemocultivos y hemograma.
  Prioridad SQL/regla: `2`
- **Prostatitis - estudio microbiológico y prueba de Meares-Stamey en CBP**
  Texto: En prostatitis bacteriana crónica, realizar evaluación microbiológica para patógenos atípicos como Chlamydia trachomatis o Mycoplasmata y efectuar la prueba de Meares-Stamey de 2 o 4 vasos.
  Prioridad SQL/regla: `1`
- **Prostatitis - ecografía transrectal solo en casos seleccionados**
  Texto: Usar ecografía transrectal solo en casos seleccionados para descartar absceso prostático; no utilizar de rutina PSA ni análisis microbiológico aislado del eyaculado para diagnosticar prostatitis bacteriana crónica.
  Prioridad SQL/regla: `2`

### Prostatitis bacteriana - tratamiento

- Clave interna: `prostatitis_tx`
- Descripción: Tratamiento de prostatitis bacteriana aguda y crónica con antibióticos dirigidos por el patógeno.
- Fuente: EAU 2025, sección 3.11.5.5, pág. 47.
- Evidencia resumida: La guía remite la prostatitis aguda a los esquemas de ITU sistémica y sitúa fluoroquinolonas, macrólidos/tetraciclinas y metronidazol como opciones dirigidas en CBP.

- **Prostatitis aguda - tratar como ITU sistémica**
  Texto: Tratar la prostatitis bacteriana aguda según las recomendaciones de ITU sistémica; en pacientes sistémicamente enfermos iniciar antibióticos parenterales bactericidas de amplio espectro y continuar por vía oral hasta completar 2-4 semanas tras la normalización clínica.
  Prioridad SQL/regla: `1`
- **Prostatitis crónica - fluoroquinolona como primera línea**
  Texto: Prescribir una fluoroquinolona como ciprofloxacino o levofloxacino como tratamiento de primera línea de prostatitis bacteriana crónica, ajustando a resistencias locales.
  Prioridad SQL/regla: `1`
- **Prostatitis crónica - macrólido o tetraciclina si hay bacterias intracelulares**
  Texto: Prescribir un macrólido como azitromicina o una tetraciclina como doxiciclina si se han identificado bacterias intracelulares como agentes causales de prostatitis bacteriana crónica.
  Prioridad SQL/regla: `1`
- **Prostatitis crónica - metronidazol en Trichomonas vaginalis**
  Texto: Prescribir metronidazol en pacientes con prostatitis bacteriana crónica por Trichomonas vaginalis.
  Prioridad SQL/regla: `1`

### Epididimitis infecciosa aguda (acute infective epididymitis)

- Clave interna: `epididymitis`
- Descripción: Diagnóstico microbiológico, cobertura empírica según riesgo sexual y ajuste posterior del tratamiento.
- Fuente: EAU 2025, sección 3.12.6, págs. 49-50.
- Evidencia resumida: La guía recuerda que en varones jóvenes sexualmente activos deben considerarse ITS y Enterobacterales, y que la historia sexual negativa no excluye ITS.

- **Epididimitis aguda - cultivos y NAAT**
  Texto: Obtener una muestra de orina de chorro medio y una muestra de primer chorro para identificación del patógeno mediante cultivo y NAAT.
  Prioridad SQL/regla: `1`
- **Epididimitis aguda - cobertura inicial según riesgo sexual**
  Texto: En hombres jóvenes sexualmente activos iniciar cobertura frente a Chlamydia trachomatis y Enterobacterales; en mayores sin factores sexuales de riesgo considerar principalmente Enterobacterales.
  Prioridad SQL/regla: `1`
- **Epididimitis aguda - manejo si se sospecha gonorrea**
  Texto: Si la infección gonocócica es probable, administrar ceftriaxona 1000 mg IM o IV en dosis única además de un antibiótico activo frente a Chlamydia trachomatis.
  Prioridad SQL/regla: `1`
- **Epididimitis aguda - ajustar antibiótico y duración**
  Texto: Ajustar el antibiótico una vez identificado el patógeno y adaptar la duración según la respuesta clínica.
  Prioridad SQL/regla: `2`
- **Epididimitis aguda - notificación y tratamiento de contactos**
  Texto: Seguir las políticas nacionales de notificación, rastreo y tratamiento de contactos en infecciones de transmisión sexual.
  Prioridad SQL/regla: `1`
- **Epididimitis aguda - regímenes empíricos sugeridos**
  Texto: En bajo riesgo de gonorrea puede usarse levofloxacino 500 mg VO al día durante 10-14 días o doxiciclina más trimetoprim-sulfametoxazol; en varones no sexualmente activos puede usarse levofloxacino o trimetoprim-sulfametoxazol durante 10-14 días.
  Prioridad SQL/regla: `2`

### Gangrena de Fournier (Fournier's gangrene)

- Clave interna: `fournier`
- Descripción: Antibióticos de amplio espectro, desbridamiento precoz y ausencia de beneficio consistente de terapias adyuvantes.
- Fuente: EAU 2025, sección 3.13.5, pág. 52.
- Evidencia resumida: La guía prioriza antibióticos inmediatos y desbridamiento repetido en menos de 24 horas; las terapias adyuvantes no tienen evidencia consistente de beneficio.

- **Fournier - antibióticos de amplio espectro desde la presentación**
  Texto: Iniciar antibióticos de amplio espectro al momento de la presentación y refinarlos después según cultivos y evolución clínica.
  Prioridad SQL/regla: `1`
- **Fournier - desbridamiento repetido en menos de 24 horas**
  Texto: Realizar desbridamiento quirúrgico repetido dentro de las primeras 24 horas desde la presentación.
  Prioridad SQL/regla: `1`
- **Fournier - no usar terapias adyuvantes fuera de ensayos**
  Texto: No utilizar tratamientos adyuvantes para gangrena de Fournier fuera del contexto de ensayos clínicos.
  Prioridad SQL/regla: `2`
- **Fournier - ejemplos de esquemas antimicrobianos**
  Texto: Ejemplos de esquemas sugeridos incluyen piperacilina/tazobactam más vancomicina; imipenem/cilastatina; meropenem; ertapenem; o cefotaxima combinada con metronidazol o clindamicina, seleccionando según microbiología local y gravedad.
  Prioridad SQL/regla: `2`

### Verrugas anogenitales por VPH (anogenital warts)

- Clave interna: `hpv_warts`
- Descripción: Tratamiento tópico y procedimientos para verrugas anogenitales en hombres.
- Fuente: EAU 2025, sección 3.14.6.3, pág. 54.
- Evidencia resumida: La guía resume evidencia para imiquimod, sinecatequinas, podofilotoxina y procedimientos físicos o quirúrgicos.

- **VPH - imiquimod para verrugas anogenitales**
  Texto: Usar imiquimod 5% autoadministrado sobre todas las verrugas externas durante la noche, tres veces por semana, por hasta 16 semanas.
  Prioridad SQL/regla: `1`
- **VPH - sinecatequinas para verrugas anogenitales**
  Texto: Usar sinecatequinas al 15% o 10% tres veces al día hasta el aclaramiento completo o por un máximo de 16 semanas.
  Prioridad SQL/regla: `1`
- **VPH - podofilotoxina para verrugas anogenitales**
  Texto: Usar podofilotoxina al 0.5% aplicada dos veces al día durante tres días, seguida de cuatro días de descanso, por hasta 4-5 semanas.
  Prioridad SQL/regla: `1`
- **VPH - crioterapia o cirugía según decisión informada**
  Texto: Usar crioterapia o tratamiento quirúrgico (escisión, electrocirugía, electrocauterio o láser) tras una discusión informada con el paciente.
  Prioridad SQL/regla: `1`

### Circuncisión masculina y VPH

- Clave interna: `hpv_circumcision`
- Descripción: Circuncisión masculina como intervención preventiva adicional frente a enfermedad relacionada con VPH.
- Fuente: EAU 2025, sección 3.14.7, pág. 55.
- Evidencia resumida: Dos revisiones sistemáticas mostraron asociación inversa entre circuncisión masculina y prevalencia genital de VPH.

- **VPH - discutir circuncisión masculina**
  Texto: Discutir la circuncisión masculina con el paciente como intervención preventiva adicional y única frente a enfermedades relacionadas con VPH.
  Prioridad SQL/regla: `1`

### Vacunación terapéutica contra VPH en hombres

- Clave interna: `hpv_therapeutic_vaccine`
- Descripción: Uso de vacuna terapéutica en hombres tras resección de neoplasia anal intraepitelial de alto grado.
- Fuente: EAU 2025, sección 3.14.8, pág. 55.
- Evidencia resumida: La evidencia es limitada, pero la guía permite ofrecer vacuna tras resección quirúrgica de neoplasia anal intraepitelial de alto grado.

- **VPH - vacuna terapéutica tras lesión anal intraepitelial de alto grado**
  Texto: Ofrecer vacuna contra VPH a varones después de la extirpación quirúrgica de neoplasia anal intraepitelial de alto grado.
  Prioridad SQL/regla: `2`

### Vacunación profiláctica contra VPH en hombres

- Clave interna: `hpv_prophylactic_vaccine`
- Descripción: Vacunación temprana y estrategias de comunicación para mejorar aceptación de vacuna contra VPH.
- Fuente: EAU 2025, sección 3.14.9, pág. 56.
- Evidencia resumida: La guía apoya la vacunación temprana antes del inicio de la actividad sexual y mejores estrategias de comunicación para aumentar cobertura.

- **VPH - vacunación profiláctica temprana**
  Texto: Ofrecer vacunación temprana contra VPH a los niños antes del inicio de la actividad sexual.
  Prioridad SQL/regla: `1`
- **VPH - mejorar comunicación sobre vacunación**
  Texto: Aplicar estrategias diversas de comunicación para mejorar el conocimiento sobre la vacunación contra VPH en hombres jóvenes.
  Prioridad SQL/regla: `1`

### Herpes genital por VHS/HSV

- Clave interna: `genital_hsv`
- Descripción: Diagnóstico clínico y virológico del herpes genital y esquemas para primer episodio y recurrencias.
- Fuente: EAU 2025, sección 3.15.4, pág. 58.
- Evidencia resumida: La guía recomienda confirmar por PCR o cultivo desde la lesión, tratar el primer episodio y usar esquemas antivirales establecidos para primer episodio y recurrencias.

- **Herpes genital - historia sexual y clínica completa**
  Texto: Obtener una historia clínica completa, incluida historia de contactos sexuales previos, en todos los pacientes con úlceras genitales potencialmente relacionadas con HSV.
  Prioridad SQL/regla: `1`
- **Herpes genital - confirmar con PCR o cultivo desde la lesión**
  Texto: Confirmar el diagnóstico con hisopo de la lesión y prueba virológica tipo específica como PCR o cultivo.
  Prioridad SQL/regla: `1`
- **Herpes genital - tratar el primer episodio clínico**
  Texto: Tratar el primer episodio clínico de infección genital por HSV.
  Prioridad SQL/regla: `1`
- **Herpes genital - esquemas para primer episodio**
  Texto: Para primer episodio pueden usarse aciclovir 400 mg VO cada 8 horas por 10 días, aciclovir 200 mg VO cinco veces al día por 10 días, o valaciclovir 500 mg VO cada 12 horas por 10 días.
  Prioridad SQL/regla: `2`
- **Herpes genital - esquemas para recurrencias**
  Texto: Para recurrencias pueden usarse aciclovir 400 mg VO cada 8 horas por 5 días, aciclovir 800 mg VO cada 12 horas por 5 días, aciclovir 800 mg VO cada 8 horas por 2 días, o valaciclovir 500 mg VO cada 12 horas por 3 días.
  Prioridad SQL/regla: `2`

### Tuberculosis genitourinaria (GUTB)

- Clave interna: `gutb`
- Descripción: Historia clínica, baciloscopias, cultivos, PCR, imagen y tratamiento de GUTB y TB multirresistente.
- Fuente: EAU 2025, sección 3.16.5, pág. 61.
- Evidencia resumida: La guía resume el papel de historia previa de TB, baciloscopias, cultivos seriados, PCR, imagen y el régimen estándar HRZE/HR para enfermedad nueva.

- **GUTB - historia clínica completa con antecedente de TB**
  Texto: Tomar una historia clínica completa, incluyendo antecedente de tuberculosis pulmonar o extrapulmonar, en pacientes con síntomas genitourinarios persistentes e inespecíficos sin causa identificable.
  Prioridad SQL/regla: `1`
- **GUTB - baciloscopia en muestras urinarias y relacionadas**
  Texto: Realizar baciloscopia con Ziehl-Neelsen o auramina en orina, semen, tejido, exudado o líquido de masaje prostático en sospecha de tuberculosis genitourinaria.
  Prioridad SQL/regla: `2`
- **GUTB - cultivo seriado de bacilos ácido-alcohol resistentes**
  Texto: Realizar cultivo para bacilos ácido-alcohol resistentes en tres muestras de orina de primer chorro en días consecutivos.
  Prioridad SQL/regla: `1`
- **GUTB - PCR como complemento del estándar microbiológico**
  Texto: Usar un sistema de PCR recomendado además del estándar microbiológico en muestras de orina de pacientes con signos y síntomas de GUTB.
  Prioridad SQL/regla: `2`
- **GUTB - imagen junto con cultivo y/o PCR**
  Texto: Usar estudios de imagen en combinación con cultivo y/o PCR para apoyar el diagnóstico y valorar localización y extensión del daño genitourinario.
  Prioridad SQL/regla: `2`
- **GUTB - tratamiento médico como primera línea**
  Texto: Usar tratamiento médico como primera línea en la tuberculosis genitourinaria.
  Prioridad SQL/regla: `1`
- **GUTB - régimen estándar de seis meses**
  Texto: Usar un régimen diario de seis meses para GUTB recién diagnosticada: fase intensiva de dos meses con isoniazida, rifampicina, pirazinamida y etambutol, seguida de cuatro meses con isoniazida y rifampicina.
  Prioridad SQL/regla: `1`
- **GUTB - manejo de TB multirresistente**
  Texto: Tratar la tuberculosis multirresistente con un régimen individualizado que incluya al menos cinco fármacos eficaces durante la fase intensiva, incluida pirazinamida y cuatro fármacos antituberculosos de segunda línea fundamentales.
  Prioridad SQL/regla: `1`

### Profilaxis antibiótica peri-procedimiento urológico

- Clave interna: `peri_prophylaxis`
- Descripción: Indicaciones y no indicaciones de profilaxis antibiótica antes o después de procedimientos urológicos y biopsia prostática.
- Fuente: EAU 2025, sección 3.17.3, págs. 66-68.
- Evidencia resumida: La guía delimita procedimientos sin profilaxis, con profilaxis de dosis única y estrategias específicas para biopsia prostática, favoreciendo el enfoque transperineal.

- **Profilaxis peri-procedimiento - procedimientos en los que no debe usarse**
  Texto: No usar profilaxis antibiótica para reducir ITU sintomática tras urodinamia, cistoscopia ni litotricia extracorpórea por ondas de choque.
  Prioridad SQL/regla: `1`
- **Profilaxis peri-procedimiento - ureteroscopia**
  Texto: Usar profilaxis antibiótica para reducir ITU sintomática después de ureteroscopia.
  Prioridad SQL/regla: `2`
- **Profilaxis peri-procedimiento - nefrolitotomía percutánea**
  Texto: Usar profilaxis antibiótica en dosis única para reducir ITU clínica después de nefrolitotomía percutánea.
  Prioridad SQL/regla: `1`
- **Profilaxis peri-procedimiento - RTU de próstata**
  Texto: Usar profilaxis antibiótica para reducir complicaciones infecciosas en hombres sometidos a resección transuretral de próstata.
  Prioridad SQL/regla: `1`
- **Profilaxis peri-procedimiento - RTU vesical de alto riesgo**
  Texto: Usar profilaxis antibiótica en pacientes de alto riesgo sometidos a resección transuretral de vejiga.
  Prioridad SQL/regla: `2`
- **Biopsia prostática - preferir enfoque transperineal**
  Texto: Realizar biopsia prostática por vía transperineal por su menor riesgo de complicaciones infecciosas y mejor alineación con principios de antimicrobial stewardship.
  Prioridad SQL/regla: `1`
- **Biopsia prostática transrectal - limpieza rectal con povidona yodada**
  Texto: Usar limpieza rectal con povidona yodada antes de la biopsia prostática transrectal.
  Prioridad SQL/regla: `1`
- **Biopsia prostática - no usar fluoroquinolonas**
  Texto: No usar fluoroquinolonas para profilaxis de biopsia prostática, en línea con la decisión final de la Comisión Europea sobre esta indicación.
  Prioridad SQL/regla: `1`
- **Biopsia prostática transrectal - estrategias profilácticas preferidas**
  Texto: Para profilaxis de biopsia prostática transrectal, preferir profilaxis dirigida basada en hisopo rectal o coprocultivo; como segunda opción puede considerarse profilaxis aumentada con dos o más clases de antibióticos. Revisar la guía local antes de usar fosfomicina, cefalosporinas o aminoglucósidos como alternativas.
  Prioridad SQL/regla: `1`

