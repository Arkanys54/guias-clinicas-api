from pathlib import Path
from collections import defaultdict

base = Path(r"C:\Users\userx\Documents\Trabajo Propuesta\prototipo guias clinicas\Backend1\GuiasClinicasAPI\Examples")
base.mkdir(parents=True, exist_ok=True)
sql_path = base / "eau_urological_infections_2025_seed.sql"
md_path = base / "eau_urological_infections_2025_structured_extraction.md"

guide = {
    "title": "EAU Guidelines on Urological Infections 2025",
    "description": "Carga estructurada basada en las tablas y apartados de summary of evidence and recommendations de la guía EAU 2025 sobre infecciones urológicas.",
    "link": "EAU-Guidelines-on-Urological-infections-2025_2025-05-24-110339_pxmf.pdf",
    "evidence_level": "Mixto",
    "update_date": "2025-03-01",
}

hallazgos = []
recs = []

def add_h(key, name, description, source, evidence):
    hallazgos.append({
        "key": key,
        "name": name,
        "description": description,
        "source": source,
        "evidence": evidence,
    })

def add_r(key, hallazgo_key, title, text, priority=1, extra=""):
    recs.append({
        "key": key,
        "hallazgo_key": hallazgo_key,
        "title": title,
        "text": text,
        "priority": priority,
        "extra": extra,
    })

add_h("abu_management", "Bacteriuria asintomática (ABU / asymptomatic bacteriuria)", "Tamizaje y tratamiento de bacteriuria asintomática: escenarios en los que no se debe tratar, embarazo y procedimientos urológicos que lesionan la mucosa.", "EAU 2025, sección 3.3.7, pág. 15.", "La guía resume que tratar la ABU no aporta beneficio en la mayoría de grupos sin indicación específica, puede ser perjudicial en ITU recurrente y sí es útil antes de procedimientos urológicos que lesionan mucosa y en embarazo.")
add_h("cystitis_dx", "Cistitis aguda (acute cystitis) - diagnóstico", "Diagnóstico clínico y de laboratorio de cistitis aguda sin signos sistémicos.", "EAU 2025, sección 3.4.3.4, pág. 16.", "El diagnóstico puede basarse en síntomas urinarios bajos y ausencia de flujo vaginal; el dipstick y el cultivo se reservan según el contexto clínico.")
add_h("cystitis_non_antibiotic", "Cistitis aguda - manejo no antibiótico", "Estrategias ahorradoras de antibióticos y nutracéuticos para cistitis aguda y recurrencias.", "EAU 2025, sección 3.4.4.1.4, pág. 19.", "La guía reporta evidencia para algunas combinaciones nutracéuticas, pero insiste en informar al paciente sobre la heterogeneidad de la evidencia.")
add_h("cystitis_antibiotic", "Cistitis aguda - tratamiento antibiótico", "Tratamiento antimicrobiano de primera línea, alternativas, consideraciones en hombres, embarazo e insuficiencia renal.", "EAU 2025, secciones 3.4.4.2 a 3.4.4.5, págs. 19-21.", "La guía prioriza fosfomicina, pivmecillinam y nitrofurantoína, y desalienta aminopenicilinas y fluoroquinolonas para cistitis simple.")
add_h("recurrent_cystitis", "Cistitis recurrente (recurrent cystitis)", "Diagnóstico, profilaxis no antibiótica y antibiótica, y autocuidado en cistitis recurrente.", "EAU 2025, sección 3.5.4, págs. 24-25.", "La tabla resumen integra medidas diagnósticas, hidratación, estrógenos vaginales, inmunoprofilaxis, probióticos, arándanos, D-manosa, metenamina, GAG intravesical y profilaxis antibiótica.")
add_h("pyelo_dx", "Pielonefritis (pyelonephritis) - diagnóstico", "Diagnóstico de pielonefritis con uroanálisis, cultivo e imágenes para descartar complicaciones urológicas urgentes.", "EAU 2025, sección 3.6.2, pág. 26.", "La guía enfatiza uroanálisis, cultivo con antibiograma e imagen del tracto urinario para descartar obstrucción y otras complicaciones.")
add_h("pyelo_tx", "Pielonefritis (pyelonephritis) - tratamiento", "Tratamiento ambulatorio y hospitalario de pielonefritis y transición de terapia IV a oral.", "EAU 2025, sección 3.6.3.3, pág. 27.", "Se recomiendan fluoroquinolonas de curso corto en ambulatorio, antibióticos IV iniciales en hospitalizados y evitar nitrofurantoína, fosfomicina oral y pivmecillinam.")
add_h("systemic_uti", "Infección urinaria sistémica (systemic UTI)", "Antibioterapia empírica intravenosa, cobertura de BLEE, manejo de factores complicantes y seguimiento.", "EAU 2025, sección 3.7.4, pág. 31.", "La guía resume esquemas empíricos IV, restricciones para ciprofloxacino, necesidad de cubrir BLEE cuando el riesgo es alto y manejo de anomalías urológicas.")
add_h("cauti_dx", "ITU asociada a catéter (CA-UTI) - diagnóstico", "Diagnóstico de CA-UTI y criterios para no sobreinterpretar piuria ni orina turbia/maloliente.", "EAU 2025, sección 3.8.3.3, pág. 32.", "La guía distingue CA-UTI de bacteriuria asociada a catéter y desaconseja usar piuria u olor/turbidez como criterio aislado.")
add_h("cauti_management", "ITU asociada a catéter (CA-UTI) - manejo y prevención", "Tratamiento, retirada o recambio de catéter, profilaxis y prevención de CA-UTI.", "EAU 2025, sección 3.8.4.8, págs. 34-35.", "La guía prioriza minimizar la cateterización, no tratar CA-ASB en general, cambiar/retirar el catéter antes del tratamiento y evitar profilaxis antibiótica rutinaria.")
add_h("urosepsis", "Urosepsis", "Reconocimiento, cultivos, antibióticos en la primera hora, control del foco y soporte vital.", "EAU 2025, sección 3.9.5.3, pág. 38.", "La guía resume la necesidad de qSOFA, cultivos previos, antibióticos de amplio espectro en la primera hora, control del foco y medidas inmediatas de soporte vital.")
add_h("urethritis", "Uretritis (urethritis)", "Diagnóstico microbiológico y tratamiento dirigido de uretritis gonocócica y no gonocócica.", "EAU 2025, sección 3.10.7, pág. 42.", "La guía prioriza Gram, NAAT, cultivo para gonorrea y tratamiento dirigido según resistencia local y el patógeno identificado.")
add_h("prostatitis_dx", "Prostatitis bacteriana - diagnóstico", "Diagnóstico de prostatitis bacteriana aguda y crónica, pruebas recomendadas y pruebas a evitar.", "EAU 2025, sección 3.11.4.8, pág. 46.", "La guía resume el uso de tirilla, cultivo, hemograma, hemocultivos, pruebas de Meares-Stamey y la evitación de masaje prostático, PSA y estudio aislado de eyaculado.")
add_h("prostatitis_tx", "Prostatitis bacteriana - tratamiento", "Tratamiento de prostatitis bacteriana aguda y crónica con antibióticos dirigidos por el patógeno.", "EAU 2025, sección 3.11.5.5, pág. 47.", "La guía remite la prostatitis aguda a los esquemas de ITU sistémica y sitúa fluoroquinolonas, macrólidos/tetraciclinas y metronidazol como opciones dirigidas en CBP.")
add_h("epididymitis", "Epididimitis infecciosa aguda (acute infective epididymitis)", "Diagnóstico microbiológico, cobertura empírica según riesgo sexual y ajuste posterior del tratamiento.", "EAU 2025, sección 3.12.6, págs. 49-50.", "La guía recuerda que en varones jóvenes sexualmente activos deben considerarse ITS y Enterobacterales, y que la historia sexual negativa no excluye ITS.")
add_h("fournier", "Gangrena de Fournier (Fournier's gangrene)", "Antibióticos de amplio espectro, desbridamiento precoz y ausencia de beneficio consistente de terapias adyuvantes.", "EAU 2025, sección 3.13.5, pág. 52.", "La guía prioriza antibióticos inmediatos y desbridamiento repetido en menos de 24 horas; las terapias adyuvantes no tienen evidencia consistente de beneficio.")
add_h("hpv_warts", "Verrugas anogenitales por VPH (anogenital warts)", "Tratamiento tópico y procedimientos para verrugas anogenitales en hombres.", "EAU 2025, sección 3.14.6.3, pág. 54.", "La guía resume evidencia para imiquimod, sinecatequinas, podofilotoxina y procedimientos físicos o quirúrgicos.")
add_h("hpv_circumcision", "Circuncisión masculina y VPH", "Circuncisión masculina como intervención preventiva adicional frente a enfermedad relacionada con VPH.", "EAU 2025, sección 3.14.7, pág. 55.", "Dos revisiones sistemáticas mostraron asociación inversa entre circuncisión masculina y prevalencia genital de VPH.")
add_h("hpv_therapeutic_vaccine", "Vacunación terapéutica contra VPH en hombres", "Uso de vacuna terapéutica en hombres tras resección de neoplasia anal intraepitelial de alto grado.", "EAU 2025, sección 3.14.8, pág. 55.", "La evidencia es limitada, pero la guía permite ofrecer vacuna tras resección quirúrgica de neoplasia anal intraepitelial de alto grado.")
add_h("hpv_prophylactic_vaccine", "Vacunación profiláctica contra VPH en hombres", "Vacunación temprana y estrategias de comunicación para mejorar aceptación de vacuna contra VPH.", "EAU 2025, sección 3.14.9, pág. 56.", "La guía apoya la vacunación temprana antes del inicio de la actividad sexual y mejores estrategias de comunicación para aumentar cobertura.")
add_h("genital_hsv", "Herpes genital por VHS/HSV", "Diagnóstico clínico y virológico del herpes genital y esquemas para primer episodio y recurrencias.", "EAU 2025, sección 3.15.4, pág. 58.", "La guía recomienda confirmar por PCR o cultivo desde la lesión, tratar el primer episodio y usar esquemas antivirales establecidos para primer episodio y recurrencias.")
add_h("gutb", "Tuberculosis genitourinaria (GUTB)", "Historia clínica, baciloscopias, cultivos, PCR, imagen y tratamiento de GUTB y TB multirresistente.", "EAU 2025, sección 3.16.5, pág. 61.", "La guía resume el papel de historia previa de TB, baciloscopias, cultivos seriados, PCR, imagen y el régimen estándar HRZE/HR para enfermedad nueva.")
add_h("peri_prophylaxis", "Profilaxis antibiótica peri-procedimiento urológico", "Indicaciones y no indicaciones de profilaxis antibiótica antes o después de procedimientos urológicos y biopsia prostática.", "EAU 2025, sección 3.17.3, págs. 66-68.", "La guía delimita procedimientos sin profilaxis, con profilaxis de dosis única y estrategias específicas para biopsia prostática, favoreciendo el enfoque transperineal.")

add_r("abu_no_general", "abu_management", "ABU - no tamizar ni tratar en la mayoría de escenarios", "No realizar tamizaje ni tratamiento de bacteriuria asintomática en mujeres sin factores de riesgo, diabetes bien controlada, mujeres posmenopáusicas, pacientes institucionalizados, pacientes con vías urinarias disfuncionales o reconstruidas, receptores de trasplante renal, candidatos a artroplastia y pacientes con ITU recurrente.", 1)
add_r("abu_no_cv_surgery", "abu_management", "ABU - no tamizar ni tratar antes de cirugía cardiovascular", "No realizar tamizaje ni tratamiento de bacteriuria asintomática antes de cirugía cardiovascular.", 2)
add_r("abu_urologic_procedure", "abu_management", "ABU - tamizar y tratar antes de procedimientos urológicos con lesión mucosa", "Tamizar y tratar bacteriuria asintomática antes de procedimientos urológicos que lesionen la mucosa.", 1)
add_r("abu_pregnancy", "abu_management", "ABU - tamizaje y tratamiento en embarazo", "Tamizar y tratar bacteriuria asintomática en embarazadas con un esquema corto estándar o con fosfomicina trometamol en dosis única, según el contexto clínico.", 2)

add_r("cystitis_dx_history", "cystitis_dx", "Cistitis aguda - diagnóstico clínico básico", "Diagnosticar cistitis en mujeres sin otros factores de riesgo de ITU sistémica a partir de una historia focalizada de síntomas urinarios bajos (disuria, frecuencia y urgencia) y ausencia de flujo vaginal.", 1)
add_r("cystitis_dx_dipstick", "cystitis_dx", "Cistitis aguda - uso de tira reactiva", "Utilizar tira reactiva urinaria como apoyo diagnóstico en la cistitis aguda.", 2)
add_r("cystitis_dx_culture", "cystitis_dx", "Cistitis aguda - cuándo pedir urocultivo", "Solicitar urocultivo si se sospecha pielonefritis aguda, si los síntomas no resuelven o reaparecen en las cuatro semanas posteriores al tratamiento, si la paciente presenta síntomas atípicos o si está embarazada.", 1)

add_r("cystitis_nonabx_inform", "cystitis_non_antibiotic", "Cistitis - informar sobre estrategias ahorradoras de antibióticos", "Aconsejar a las pacientes sobre estrategias ahorradoras de antibióticos para el tratamiento y la prevención de cistitis aguda y recurrente, explicando con claridad el nivel de evidencia de cada opción.", 1)
add_r("cystitis_nonabx_products", "cystitis_non_antibiotic", "Cistitis - combinaciones nutracéuticas con posible utilidad", "Puede considerarse el uso de combinaciones de xyloglucano, hibisco y propóleo, o de Centaurii herba, Levistici radix y Rosmarini folium, para reducir recurrencias y consumo de antibióticos, sabiendo que la recomendación es débil.", 2)

add_r("cystitis_abx_firstline", "cystitis_antibiotic", "Cistitis - antibióticos de primera línea en mujeres", "Prescribir fosfomicina trometamol 3 g dosis única, pivmecillinam 400 mg tres veces al día durante 3-5 días, o nitrofurantoína 100 mg dos veces al día durante 5 días como tratamiento de primera línea para cistitis en mujeres.", 1)
add_r("cystitis_abx_nonabx_alt", "cystitis_antibiotic", "Cistitis - terapia no antibiótica como alternativa en pacientes no geriátricas", "En pacientes no geriátricas puede considerarse terapia no antibiótica como alternativa al antibiótico, siempre mediante decisión compartida y aceptando una posible mayor carga sintomática.", 1)
add_r("cystitis_abx_avoid", "cystitis_antibiotic", "Cistitis - evitar aminopenicilinas y fluoroquinolonas", "No utilizar aminopenicilinas ni fluoroquinolonas para tratar cistitis no complicada.", 1)
add_r("cystitis_abx_special", "cystitis_antibiotic", "Cistitis - consideraciones en hombres, embarazo e insuficiencia renal", "En hombres, tratar al menos siete días y preferir trimetoprim-sulfametoxazol o una fluoroquinolona guiada por susceptibilidad; en embarazo pueden considerarse penicilinas, cefalosporinas, fosfomicina y nitrofurantoína con restricciones por trimestre; en insuficiencia renal evitar nitrofurantoína si eGFR < 30 mL/min/1.73m2 y ajustar esquemas si la TFG es < 20 mL/min.", 2)
add_r("cystitis_abx_alternatives", "cystitis_antibiotic", "Cistitis - alternativas condicionadas por susceptibilidad local", "Trimetoprim o trimetoprim-sulfametoxazol solo deberían usarse como alternativas de primera elección cuando la resistencia local de E. coli sea menor del 20%.", 2)

add_r("rcx_culture", "recurrent_cystitis", "Cistitis recurrente - confirmar con urocultivo", "Diagnosticar la cistitis recurrente mediante urocultivo.", 1)
add_r("rcx_no_extensive_workup", "recurrent_cystitis", "Cistitis recurrente - evitar estudio extenso rutinario", "No realizar un estudio extenso rutinario como cistoscopia o ecografía abdominal completa en mujeres menores de 40 años con cistitis recurrente y sin factores de riesgo.", 2)
add_r("rcx_water", "recurrent_cystitis", "Cistitis recurrente - aumento de ingesta hídrica", "Aconsejar a las mujeres premenopáusicas aumentar la ingesta de líquidos porque puede reducir el riesgo de recurrencia.", 2)
add_r("rcx_estrogen", "recurrent_cystitis", "Cistitis recurrente - estrógeno vaginal posmenopausia", "Usar reemplazo vaginal con estrógenos en mujeres posmenopáusicas para prevenir cistitis recurrente.", 1)
add_r("rcx_trial_immuno", "recurrent_cystitis", "Cistitis recurrente - inmunoprofilaxis solo en contextos regulados", "Considerar inmunoprofilaxis para reducir recurrencias únicamente en el contexto de ensayos clínicos bien regulados.", 2)
add_r("rcx_probiotics_cranberry_dmannose", "recurrent_cystitis", "Cistitis recurrente - probióticos, arándano y D-manosa con información clara de evidencia", "Aconsejar probióticos con cepas de eficacia demostrada para restauración de flora vaginal y considerar arándano o D-manosa para prevenir recurrencias, informando que la evidencia es débil o contradictoria.", 2)
add_r("rcx_methenamine", "recurrent_cystitis", "Cistitis recurrente - metenamina hipurato", "Usar metenamina hipurato para reducir episodios de cistitis recurrente en mujeres sin anomalías del tracto urinario.", 1)
add_r("rcx_gag", "recurrent_cystitis", "Cistitis recurrente - instilaciones endovesicales de ácido hialurónico", "Usar instilaciones endovesicales de ácido hialurónico o de ácido hialurónico más condroitín sulfato cuando hayan fracasado medidas menos invasivas, explicando que aún se requieren más estudios.", 2)
add_r("rcx_antimicrobial_prophylaxis", "recurrent_cystitis", "Cistitis recurrente - profilaxis antibiótica continua o poscoital", "Usar profilaxis antimicrobiana continua o poscoital cuando hayan fallado las intervenciones no antimicrobianas, tras asesorar sobre efectos adversos y patrones locales de resistencia.", 1)
add_r("rcx_self_start", "recurrent_cystitis", "Cistitis recurrente - autotratamiento corto en pacientes seleccionadas", "En pacientes con buena adherencia, considerar el autotratamiento de corta duración con antimicrobianos.", 1)
add_r("pyelo_dx_urinalysis", "pyelo_dx", "Pielonefritis - uroanálisis de rutina", "Realizar uroanálisis, incluida la valoración de leucocitos, eritrocitos y nitritos, para el diagnóstico rutinario de pielonefritis.", 1)
add_r("pyelo_dx_culture", "pyelo_dx", "Pielonefritis - urocultivo y antibiograma", "Realizar urocultivo y prueba de susceptibilidad antimicrobiana en pacientes con pielonefritis.", 1)
add_r("pyelo_dx_imaging", "pyelo_dx", "Pielonefritis - imágenes del tracto urinario", "Realizar imágenes del tracto urinario para excluir trastornos urológicos urgentes y complicaciones.", 1)

add_r("pyelo_tx_outpatient", "pyelo_tx", "Pielonefritis - tratamiento ambulatorio de primera línea", "Tratar a los pacientes con pielonefritis que no requieren hospitalización con fluoroquinolonas de curso corto como primera línea, según resistencia local.", 1)
add_r("pyelo_tx_inpatient", "pyelo_tx", "Pielonefritis - tratamiento hospitalario inicial intravenoso", "Tratar inicialmente con un régimen antimicrobiano intravenoso a los pacientes con pielonefritis que requieren hospitalización.", 1)
add_r("pyelo_tx_stepdown", "pyelo_tx", "Pielonefritis - cambio de intravenoso a oral", "Cambiar a tratamiento antimicrobiano oral a los pacientes que mejoran clínicamente tras terapia parenteral y toleran líquidos por vía oral.", 1)
add_r("pyelo_tx_avoid", "pyelo_tx", "Pielonefritis - antibióticos a evitar", "No usar nitrofurantoína, fosfomicina oral ni pivmecillinam para tratar pielonefritis.", 1)

add_r("suti_empiric_iv", "systemic_uti", "ITU sistémica - opciones empíricas intravenosas", "Usar como tratamiento empírico intravenoso amoxicilina más aminoglucósido, cefalosporina de segunda generación más aminoglucósido, o cefalosporina de tercera generación.", 1)
add_r("suti_cipro", "systemic_uti", "ITU sistémica - cuándo puede usarse ciprofloxacino", "Usar ciprofloxacino solo si la resistencia local es menor del 10%, el paciente tiene contraindicaciones para cefalosporinas de tercera generación o aminoglucósidos, o existe hipersensibilidad a beta-lactámicos.", 1)
add_r("suti_no_fq", "systemic_uti", "ITU sistémica - cuándo no usar fluoroquinolonas empíricas", "No usar ciprofloxacino ni otras fluoroquinolonas como tratamiento empírico en pacientes procedentes de servicios de urología o que hayan usado fluoroquinolonas en los últimos seis meses.", 1)
add_r("suti_manage_abnormality", "systemic_uti", "ITU sistémica - corregir factores urológicos subyacentes", "Manejar cualquier anomalía urológica y/o factor complicante subyacente junto con la antibioterapia.", 1)
add_r("suti_duration_followup", "systemic_uti", "ITU sistémica - duración y reevaluación", "Usar como referencia 5-7 días con fluoroquinolonas, 7-10 días con trimetoprim-sulfametoxazol o beta-lactámicos, reevaluar a las 48-72 horas si la respuesta es lenta y considerar que en hombres siete días pueden ser inferiores a catorce días.", 2)

add_r("cauti_dx_no_routine_culture", "cauti_dx", "CA-UTI - no urocultivo rutinario en asintomáticos", "No realizar urocultivo rutinario en pacientes cateterizados asintomáticos.", 1)
add_r("cauti_dx_no_pyuria", "cauti_dx", "CA-UTI - la piuria no define infección por sí sola", "No utilizar la piuria como único indicador de ITU asociada a catéter.", 1)
add_r("cauti_dx_no_cloudy", "cauti_dx", "CA-UTI - no usar olor o turbidez como criterio aislado", "No usar la presencia o ausencia de orina turbia o maloliente como criterio aislado para diferenciar bacteriuria asintomática de ITU asociada a catéter.", 1)

add_r("cauti_treat_symptomatic", "cauti_management", "CA-UTI - tratar las infecciones sintomáticas según ITU localizada o sistémica", "Tratar la ITU asociada a catéter sintomática según las recomendaciones para ITU localizada o sistémica.", 1)
add_r("cauti_culture_before_tx", "cauti_management", "CA-UTI - cultivo antes de iniciar antibióticos", "Tomar urocultivo antes de iniciar tratamiento antimicrobiano en pacientes cateterizados o inmediatamente después de retirar/cambiar el catéter.", 1)
add_r("cauti_asb_general", "cauti_management", "CA-UTI - no tratar CA-ASB salvo antes de intervenciones traumáticas", "No tratar la bacteriuria asintomática asociada a catéter de forma general; tratarla antes de intervenciones traumáticas de la vía urinaria como RTU de próstata.", 1)
add_r("cauti_replace_remove", "cauti_management", "CA-UTI - retirar o cambiar el catéter antes del tratamiento", "Reemplazar o retirar el catéter permanente antes de iniciar el tratamiento antimicrobiano si todavía está indicado.", 1)
add_r("cauti_no_topical", "cauti_management", "CA-UTI - no usar antisépticos o antimicrobianos tópicos", "No aplicar antisépticos ni antimicrobianos tópicos sobre el catéter, la uretra o el meato.", 1)
add_r("cauti_no_prophylaxis", "cauti_management", "CA-UTI - evitar profilaxis antimicrobiana rutinaria", "No usar antimicrobianos profilácticos de rutina para prevenir ITU asociada a catéter, ni tras retirada de sonda uretral ni en autosondaje intermitente, salvo indicación clínica muy específica.", 1)
add_r("cauti_prevention", "cauti_management", "CA-UTI - minimizar duración y favorecer catéteres hidrofílicos", "Mantener la duración de la cateterización al mínimo necesario y usar catéteres con recubrimiento hidrofílico cuando se busque reducir CA-UTI.", 1)

add_r("urosepsis_qsofa", "urosepsis", "Urosepsis - evaluación inicial con qSOFA", "Aplicar la puntuación quickSOFA para identificar pacientes con posible sepsis.", 1)
add_r("urosepsis_cultures", "urosepsis", "Urosepsis - cultivos antes del antibiótico", "Tomar urocultivo y dos juegos de hemocultivos antes de iniciar el tratamiento antimicrobiano.", 1)
add_r("urosepsis_first_hour", "urosepsis", "Urosepsis - antibiótico parenteral de amplio espectro en la primera hora", "Administrar antimicrobianos parenterales de amplio espectro y a dosis altas dentro de la primera hora tras la sospecha clínica de sepsis.", 1)
add_r("urosepsis_adjust", "urosepsis", "Urosepsis - ajustar tratamiento a cultivos", "Adaptar la terapia empírica inicial según los resultados microbiológicos cuando estén disponibles.", 1)
add_r("urosepsis_source_control", "urosepsis", "Urosepsis - control del foco", "Iniciar control del foco incluyendo retirada de cuerpos extraños, descompresión de obstrucción y drenaje de abscesos urinarios.", 1)
add_r("urosepsis_support", "urosepsis", "Urosepsis - soporte vital inmediato", "Proporcionar de inmediato medidas adecuadas de soporte vital.", 1)

add_r("urethritis_gram", "urethritis", "Uretritis - Gram o frotis uretral para orientación inicial", "Realizar tinción de Gram del exudado uretral o frotis uretral para el diagnóstico preliminar de uretritis gonocócica.", 1)
add_r("urethritis_naat", "urethritis", "Uretritis - NAAT previo al tratamiento empírico", "Realizar una prueba de amplificación de ácidos nucleicos validada en orina de primer chorro o frotis uretral antes del tratamiento empírico para diagnosticar infecciones por Chlamydia y gonococo.", 1)
add_r("urethritis_delay", "urethritis", "Uretritis - retrasar tratamiento si los síntomas son leves y es posible esperar NAAT", "Si es posible, retrasar el tratamiento hasta disponer del resultado del NAAT en pacientes con síntomas leves, para guiar mejor la elección del antibiótico.", 1)
add_r("urethritis_culture_resistance", "urethritis", "Uretritis - cultivo uretral si NAAT de gonorrea es positivo", "Realizar cultivo de exudado uretral antes de iniciar tratamiento en pacientes con NAAT positivo para gonorrea, con el fin de conocer el perfil de resistencia.", 1)
add_r("urethritis_directed", "urethritis", "Uretritis - tratar según patógeno y resistencias locales, incluyendo parejas", "Usar tratamiento dirigido por patógeno y datos locales de resistencia. Tratar también a las parejas sexuales manteniendo la confidencialidad del paciente.", 1)
add_r("urethritis_regimens", "urethritis", "Uretritis - regímenes sugeridos", "Para uretritis gonocócica usar ceftriaxona 1-2 g IM/IV dosis única más doxiciclina 100 mg VO cada 12 horas durante 7 días; si hay alergia a doxiciclina, considerar azitromicina en pauta de 4 días. Para uretritis no gonocócica usar doxiciclina 100 mg VO cada 12 horas durante 7 días; azitromicina en pauta de 4 días es alternativa.", 2)

add_r("prostatitis_no_massage", "prostatitis_dx", "Prostatitis - no realizar masaje prostático en forma aguda", "No realizar masaje prostático en prostatitis bacteriana aguda.", 1)
add_r("prostatitis_abp_basic", "prostatitis_dx", "Prostatitis - pruebas básicas en prostatitis bacteriana aguda", "En sospecha de prostatitis bacteriana aguda, realizar tirilla de orina para nitritos y leucocitos, urocultivo, hemocultivos y hemograma.", 2)
add_r("prostatitis_cbp_micro", "prostatitis_dx", "Prostatitis - estudio microbiológico y prueba de Meares-Stamey en CBP", "En prostatitis bacteriana crónica, realizar evaluación microbiológica para patógenos atípicos como Chlamydia trachomatis o Mycoplasmata y efectuar la prueba de Meares-Stamey de 2 o 4 vasos.", 1)
add_r("prostatitis_selected_us", "prostatitis_dx", "Prostatitis - ecografía transrectal solo en casos seleccionados", "Usar ecografía transrectal solo en casos seleccionados para descartar absceso prostático; no utilizar de rutina PSA ni análisis microbiológico aislado del eyaculado para diagnosticar prostatitis bacteriana crónica.", 2)

add_r("prostatitis_abp_treat", "prostatitis_tx", "Prostatitis aguda - tratar como ITU sistémica", "Tratar la prostatitis bacteriana aguda según las recomendaciones de ITU sistémica; en pacientes sistémicamente enfermos iniciar antibióticos parenterales bactericidas de amplio espectro y continuar por vía oral hasta completar 2-4 semanas tras la normalización clínica.", 1)
add_r("prostatitis_cbp_fq", "prostatitis_tx", "Prostatitis crónica - fluoroquinolona como primera línea", "Prescribir una fluoroquinolona como ciprofloxacino o levofloxacino como tratamiento de primera línea de prostatitis bacteriana crónica, ajustando a resistencias locales.", 1)
add_r("prostatitis_cbp_intracellular", "prostatitis_tx", "Prostatitis crónica - macrólido o tetraciclina si hay bacterias intracelulares", "Prescribir un macrólido como azitromicina o una tetraciclina como doxiciclina si se han identificado bacterias intracelulares como agentes causales de prostatitis bacteriana crónica.", 1)
add_r("prostatitis_cbp_tvag", "prostatitis_tx", "Prostatitis crónica - metronidazol en Trichomonas vaginalis", "Prescribir metronidazol en pacientes con prostatitis bacteriana crónica por Trichomonas vaginalis.", 1)
add_r("epididymitis_tests", "epididymitis", "Epididimitis aguda - cultivos y NAAT", "Obtener una muestra de orina de chorro medio y una muestra de primer chorro para identificación del patógeno mediante cultivo y NAAT.", 1)
add_r("epididymitis_initial_cover", "epididymitis", "Epididimitis aguda - cobertura inicial según riesgo sexual", "En hombres jóvenes sexualmente activos iniciar cobertura frente a Chlamydia trachomatis y Enterobacterales; en mayores sin factores sexuales de riesgo considerar principalmente Enterobacterales.", 1)
add_r("epididymitis_gonorrhoea", "epididymitis", "Epididimitis aguda - manejo si se sospecha gonorrea", "Si la infección gonocócica es probable, administrar ceftriaxona 1000 mg IM o IV en dosis única además de un antibiótico activo frente a Chlamydia trachomatis.", 1)
add_r("epididymitis_adjust", "epididymitis", "Epididimitis aguda - ajustar antibiótico y duración", "Ajustar el antibiótico una vez identificado el patógeno y adaptar la duración según la respuesta clínica.", 2)
add_r("epididymitis_contacts", "epididymitis", "Epididimitis aguda - notificación y tratamiento de contactos", "Seguir las políticas nacionales de notificación, rastreo y tratamiento de contactos en infecciones de transmisión sexual.", 1)
add_r("epididymitis_regimens", "epididymitis", "Epididimitis aguda - regímenes empíricos sugeridos", "En bajo riesgo de gonorrea puede usarse levofloxacino 500 mg VO al día durante 10-14 días o doxiciclina más trimetoprim-sulfametoxazol; en varones no sexualmente activos puede usarse levofloxacino o trimetoprim-sulfametoxazol durante 10-14 días.", 2)

add_r("fournier_abx", "fournier", "Fournier - antibióticos de amplio espectro desde la presentación", "Iniciar antibióticos de amplio espectro al momento de la presentación y refinarlos después según cultivos y evolución clínica.", 1)
add_r("fournier_debridement", "fournier", "Fournier - desbridamiento repetido en menos de 24 horas", "Realizar desbridamiento quirúrgico repetido dentro de las primeras 24 horas desde la presentación.", 1)
add_r("fournier_no_adjuncts", "fournier", "Fournier - no usar terapias adyuvantes fuera de ensayos", "No utilizar tratamientos adyuvantes para gangrena de Fournier fuera del contexto de ensayos clínicos.", 2)
add_r("fournier_regimens", "fournier", "Fournier - ejemplos de esquemas antimicrobianos", "Ejemplos de esquemas sugeridos incluyen piperacilina/tazobactam más vancomicina; imipenem/cilastatina; meropenem; ertapenem; o cefotaxima combinada con metronidazol o clindamicina, seleccionando según microbiología local y gravedad.", 2)

add_r("hpv_warts_imiquimod", "hpv_warts", "VPH - imiquimod para verrugas anogenitales", "Usar imiquimod 5% autoadministrado sobre todas las verrugas externas durante la noche, tres veces por semana, por hasta 16 semanas.", 1)
add_r("hpv_warts_sinecatechins", "hpv_warts", "VPH - sinecatequinas para verrugas anogenitales", "Usar sinecatequinas al 15% o 10% tres veces al día hasta el aclaramiento completo o por un máximo de 16 semanas.", 1)
add_r("hpv_warts_podophyllotoxin", "hpv_warts", "VPH - podofilotoxina para verrugas anogenitales", "Usar podofilotoxina al 0.5% aplicada dos veces al día durante tres días, seguida de cuatro días de descanso, por hasta 4-5 semanas.", 1)
add_r("hpv_warts_procedures", "hpv_warts", "VPH - crioterapia o cirugía según decisión informada", "Usar crioterapia o tratamiento quirúrgico (escisión, electrocirugía, electrocauterio o láser) tras una discusión informada con el paciente.", 1)
add_r("hpv_circ", "hpv_circumcision", "VPH - discutir circuncisión masculina", "Discutir la circuncisión masculina con el paciente como intervención preventiva adicional y única frente a enfermedades relacionadas con VPH.", 1)
add_r("hpv_therapeutic", "hpv_therapeutic_vaccine", "VPH - vacuna terapéutica tras lesión anal intraepitelial de alto grado", "Ofrecer vacuna contra VPH a varones después de la extirpación quirúrgica de neoplasia anal intraepitelial de alto grado.", 2)
add_r("hpv_prophylactic_early", "hpv_prophylactic_vaccine", "VPH - vacunación profiláctica temprana", "Ofrecer vacunación temprana contra VPH a los niños antes del inicio de la actividad sexual.", 1)
add_r("hpv_prophylactic_comms", "hpv_prophylactic_vaccine", "VPH - mejorar comunicación sobre vacunación", "Aplicar estrategias diversas de comunicación para mejorar el conocimiento sobre la vacunación contra VPH en hombres jóvenes.", 1)

add_r("hsv_history", "genital_hsv", "Herpes genital - historia sexual y clínica completa", "Obtener una historia clínica completa, incluida historia de contactos sexuales previos, en todos los pacientes con úlceras genitales potencialmente relacionadas con HSV.", 1)
add_r("hsv_confirm", "genital_hsv", "Herpes genital - confirmar con PCR o cultivo desde la lesión", "Confirmar el diagnóstico con hisopo de la lesión y prueba virológica tipo específica como PCR o cultivo.", 1)
add_r("hsv_treat_first", "genital_hsv", "Herpes genital - tratar el primer episodio clínico", "Tratar el primer episodio clínico de infección genital por HSV.", 1)
add_r("hsv_first_regimen", "genital_hsv", "Herpes genital - esquemas para primer episodio", "Para primer episodio pueden usarse aciclovir 400 mg VO cada 8 horas por 10 días, aciclovir 200 mg VO cinco veces al día por 10 días, o valaciclovir 500 mg VO cada 12 horas por 10 días.", 2)
add_r("hsv_recurrent_regimen", "genital_hsv", "Herpes genital - esquemas para recurrencias", "Para recurrencias pueden usarse aciclovir 400 mg VO cada 8 horas por 5 días, aciclovir 800 mg VO cada 12 horas por 5 días, aciclovir 800 mg VO cada 8 horas por 2 días, o valaciclovir 500 mg VO cada 12 horas por 3 días.", 2)

add_r("gutb_history", "gutb", "GUTB - historia clínica completa con antecedente de TB", "Tomar una historia clínica completa, incluyendo antecedente de tuberculosis pulmonar o extrapulmonar, en pacientes con síntomas genitourinarios persistentes e inespecíficos sin causa identificable.", 1)
add_r("gutb_smear", "gutb", "GUTB - baciloscopia en muestras urinarias y relacionadas", "Realizar baciloscopia con Ziehl-Neelsen o auramina en orina, semen, tejido, exudado o líquido de masaje prostático en sospecha de tuberculosis genitourinaria.", 2)
add_r("gutb_culture", "gutb", "GUTB - cultivo seriado de bacilos ácido-alcohol resistentes", "Realizar cultivo para bacilos ácido-alcohol resistentes en tres muestras de orina de primer chorro en días consecutivos.", 1)
add_r("gutb_pcr", "gutb", "GUTB - PCR como complemento del estándar microbiológico", "Usar un sistema de PCR recomendado además del estándar microbiológico en muestras de orina de pacientes con signos y síntomas de GUTB.", 2)
add_r("gutb_imaging", "gutb", "GUTB - imagen junto con cultivo y/o PCR", "Usar estudios de imagen en combinación con cultivo y/o PCR para apoyar el diagnóstico y valorar localización y extensión del daño genitourinario.", 2)
add_r("gutb_firstline", "gutb", "GUTB - tratamiento médico como primera línea", "Usar tratamiento médico como primera línea en la tuberculosis genitourinaria.", 1)
add_r("gutb_standard_regimen", "gutb", "GUTB - régimen estándar de seis meses", "Usar un régimen diario de seis meses para GUTB recién diagnosticada: fase intensiva de dos meses con isoniazida, rifampicina, pirazinamida y etambutol, seguida de cuatro meses con isoniazida y rifampicina.", 1)
add_r("gutb_mdr", "gutb", "GUTB - manejo de TB multirresistente", "Tratar la tuberculosis multirresistente con un régimen individualizado que incluya al menos cinco fármacos eficaces durante la fase intensiva, incluida pirazinamida y cuatro fármacos antituberculosos de segunda línea fundamentales.", 1)

add_r("peri_no_proph", "peri_prophylaxis", "Profilaxis peri-procedimiento - procedimientos en los que no debe usarse", "No usar profilaxis antibiótica para reducir ITU sintomática tras urodinamia, cistoscopia ni litotricia extracorpórea por ondas de choque.", 1)
add_r("peri_ureteroscopy", "peri_prophylaxis", "Profilaxis peri-procedimiento - ureteroscopia", "Usar profilaxis antibiótica para reducir ITU sintomática después de ureteroscopia.", 2)
add_r("peri_pnl", "peri_prophylaxis", "Profilaxis peri-procedimiento - nefrolitotomía percutánea", "Usar profilaxis antibiótica en dosis única para reducir ITU clínica después de nefrolitotomía percutánea.", 1)
add_r("peri_turp", "peri_prophylaxis", "Profilaxis peri-procedimiento - RTU de próstata", "Usar profilaxis antibiótica para reducir complicaciones infecciosas en hombres sometidos a resección transuretral de próstata.", 1)
add_r("peri_turb", "peri_prophylaxis", "Profilaxis peri-procedimiento - RTU vesical de alto riesgo", "Usar profilaxis antibiótica en pacientes de alto riesgo sometidos a resección transuretral de vejiga.", 2)
add_r("peri_transperineal", "peri_prophylaxis", "Biopsia prostática - preferir enfoque transperineal", "Realizar biopsia prostática por vía transperineal por su menor riesgo de complicaciones infecciosas y mejor alineación con principios de antimicrobial stewardship.", 1)
add_r("peri_povidone", "peri_prophylaxis", "Biopsia prostática transrectal - limpieza rectal con povidona yodada", "Usar limpieza rectal con povidona yodada antes de la biopsia prostática transrectal.", 1)
add_r("peri_no_fq", "peri_prophylaxis", "Biopsia prostática - no usar fluoroquinolonas", "No usar fluoroquinolonas para profilaxis de biopsia prostática, en línea con la decisión final de la Comisión Europea sobre esta indicación.", 1)
add_r("peri_transrectal_options", "peri_prophylaxis", "Biopsia prostática transrectal - estrategias profilácticas preferidas", "Para profilaxis de biopsia prostática transrectal, preferir profilaxis dirigida basada en hisopo rectal o coprocultivo; como segunda opción puede considerarse profilaxis aumentada con dos o más clases de antibióticos. Revisar la guía local antes de usar fosfomicina, cefalosporinas o aminoglucósidos como alternativas.", 1)

hallazgo_map = {h['key']: h for h in hallazgos}
for r in recs:
    base = hallazgo_map[r['hallazgo_key']]
    just = f"{base['source']} {base['evidence']}"
    if r['priority'] == 1:
        just += " Fuerza de recomendación resumida: fuerte o equivalente prioritario en la tabla de la guía."
    elif r['priority'] == 2:
        just += " Fuerza de recomendación resumida: débil o contextual; revisar texto completo de la guía si el caso es complejo."
    else:
        just += " Elemento complementario extraído del texto o de una tabla terapéutica asociada."
    if r['extra']:
        just += " " + r['extra']
    r['justification'] = just

def esc(value: str) -> str:
    return value.replace("'", "''")

lines = []
lines.append("SET NOCOUNT ON;")
lines.append("BEGIN TRY")
lines.append("    BEGIN TRANSACTION;")
lines.append("")
lines.append(f"    DECLARE @GuiaTitulo NVARCHAR(255) = N'{esc(guide['title'])}';")
lines.append(f"    DECLARE @GuiaDescripcion NVARCHAR(MAX) = N'{esc(guide['description'])}';")
lines.append(f"    DECLARE @GuiaEnlace NVARCHAR(MAX) = N'{esc(guide['link'])}';")
lines.append(f"    DECLARE @GuiaNivel NVARCHAR(20) = N'{esc(guide['evidence_level'])}';")
lines.append(f"    DECLARE @GuiaFecha DATETIME = '{guide['update_date']}';")
lines.append("    DECLARE @GuiaId INT;")
lines.append("")
lines.append("    MERGE guias_clinicas AS target")
lines.append("    USING (SELECT @GuiaTitulo AS Titulo, @GuiaDescripcion AS Descripcion, @GuiaEnlace AS EnlaceDocumento, @GuiaNivel AS NivelEvidencia, @GuiaFecha AS FechaActualizacion) AS source")
lines.append("        ON target.Titulo = source.Titulo")
lines.append("    WHEN MATCHED THEN")
lines.append("        UPDATE SET target.Descripcion = source.Descripcion,")
lines.append("                   target.EnlaceDocumento = source.EnlaceDocumento,")
lines.append("                   target.NivelEvidencia = source.NivelEvidencia,")
lines.append("                   target.FechaActualizacion = source.FechaActualizacion")
lines.append("    WHEN NOT MATCHED THEN")
lines.append("        INSERT (Titulo, Descripcion, EnlaceDocumento, NivelEvidencia, FechaActualizacion)")
lines.append("        VALUES (source.Titulo, source.Descripcion, source.EnlaceDocumento, source.NivelEvidencia, source.FechaActualizacion);")
lines.append("")
lines.append("    SELECT @GuiaId = Id FROM guias_clinicas WHERE Titulo = @GuiaTitulo;")
lines.append("")
lines.append("    IF OBJECT_ID('tempdb..#HallazgosSeed') IS NOT NULL DROP TABLE #HallazgosSeed;")
lines.append("    CREATE TABLE #HallazgosSeed (")
lines.append("        Clave NVARCHAR(100) NOT NULL PRIMARY KEY,")
lines.append("        Nombre NVARCHAR(255) NOT NULL,")
lines.append("        Descripcion NVARCHAR(MAX) NULL")
lines.append("    );")
lines.append("")
for h in hallazgos:
    lines.append(f"    INSERT INTO #HallazgosSeed (Clave, Nombre, Descripcion) VALUES (N'{esc(h['key'])}', N'{esc(h['name'])}', N'{esc(h['description'])}');")
lines.append("")
lines.append("    IF OBJECT_ID('tempdb..#RecomendacionesSeed') IS NOT NULL DROP TABLE #RecomendacionesSeed;")
lines.append("    CREATE TABLE #RecomendacionesSeed (")
lines.append("        Clave NVARCHAR(120) NOT NULL PRIMARY KEY,")
lines.append("        HallazgoClave NVARCHAR(100) NOT NULL,")
lines.append("        Titulo NVARCHAR(255) NOT NULL,")
lines.append("        Texto NVARCHAR(MAX) NOT NULL,")
lines.append("        Justificacion NVARCHAR(MAX) NULL,")
lines.append("        Prioridad INT NOT NULL")
lines.append("    );")
lines.append("")
for r in recs:
    lines.append(f"    INSERT INTO #RecomendacionesSeed (Clave, HallazgoClave, Titulo, Texto, Justificacion, Prioridad) VALUES (N'{esc(r['key'])}', N'{esc(r['hallazgo_key'])}', N'{esc(r['title'])}', N'{esc(r['text'])}', N'{esc(r['justification'])}', {r['priority']});")
lines.append("")
lines.append("    MERGE hallazgos AS target")
lines.append("    USING #HallazgosSeed AS source")
lines.append("        ON target.Nombre = source.Nombre")
lines.append("    WHEN MATCHED THEN")
lines.append("        UPDATE SET target.Descripcion = source.Descripcion")
lines.append("    WHEN NOT MATCHED THEN")
lines.append("        INSERT (Nombre, Descripcion) VALUES (source.Nombre, source.Descripcion);")
lines.append("")
lines.append("    MERGE recomendaciones AS target")
lines.append("    USING (")
lines.append("        SELECT @GuiaId AS GuiaId, Titulo, Texto, Justificacion, Prioridad")
lines.append("        FROM #RecomendacionesSeed")
lines.append("    ) AS source")
lines.append("        ON target.GuiaId = source.GuiaId AND target.Titulo = source.Titulo AND target.Texto = source.Texto")
lines.append("    WHEN MATCHED THEN")
lines.append("        UPDATE SET target.Justificacion = source.Justificacion")
lines.append("    WHEN NOT MATCHED THEN")
lines.append("        INSERT (GuiaId, Titulo, Texto, Justificacion)")
lines.append("        VALUES (source.GuiaId, source.Titulo, source.Texto, source.Justificacion);")
lines.append("")
lines.append("    INSERT INTO reglas (HallazgoId, RecomendacionId, Prioridad)")
lines.append("    SELECT h.Id, r.Id, s.Prioridad")
lines.append("    FROM #RecomendacionesSeed s")
lines.append("    INNER JOIN #HallazgosSeed hs ON hs.Clave = s.HallazgoClave")
lines.append("    INNER JOIN hallazgos h ON h.Nombre = hs.Nombre")
lines.append("    INNER JOIN recomendaciones r ON r.GuiaId = @GuiaId AND r.Titulo = s.Titulo AND r.Texto = s.Texto")
lines.append("    WHERE NOT EXISTS (")
lines.append("        SELECT 1 FROM reglas x WHERE x.HallazgoId = h.Id AND x.RecomendacionId = r.Id")
lines.append("    );")
lines.append("")
lines.append("    DROP TABLE #RecomendacionesSeed;")
lines.append("    DROP TABLE #HallazgosSeed;")
lines.append("    COMMIT TRANSACTION;")
lines.append("END TRY")
lines.append("BEGIN CATCH")
lines.append("    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;")
lines.append("    THROW;")
lines.append("END CATCH;")

sql_path.write_text("\n".join(lines) + "\n", encoding="utf-8")

grouped = defaultdict(list)
for r in recs:
    grouped[r['hallazgo_key']].append(r)

md = []
md.append(f"# {guide['title']}")
md.append("")
md.append("## Metadatos")
md.append("")
md.append(f"- Título en BD: `{guide['title']}`")
md.append(f"- Fecha usada en script: `{guide['update_date']}`")
md.append(f"- Nivel de evidencia en `guias_clinicas`: `{guide['evidence_level']}`")
md.append(f"- Archivo fuente: `{guide['link']}`")
md.append(f"- Hallazgos preparados: `{len(hallazgos)}`")
md.append(f"- Recomendaciones preparadas: `{len(recs)}`")
md.append("")
md.append("## Hallazgos y recomendaciones")
md.append("")
for h in hallazgos:
    md.append(f"### {h['name']}")
    md.append("")
    md.append(f"- Clave interna: `{h['key']}`")
    md.append(f"- Descripción: {h['description']}")
    md.append(f"- Fuente: {h['source']}")
    md.append(f"- Evidencia resumida: {h['evidence']}")
    md.append("")
    for r in grouped[h['key']]:
        md.append(f"- **{r['title']}**")
        md.append(f"  Texto: {r['text']}")
        md.append(f"  Prioridad SQL/regla: `{r['priority']}`")
    md.append("")
md_path.write_text("\n".join(md) + "\n", encoding="utf-8")

print(sql_path)
print(md_path)
print(f"hallazgos={len(hallazgos)} recomendaciones={len(recs)}")
