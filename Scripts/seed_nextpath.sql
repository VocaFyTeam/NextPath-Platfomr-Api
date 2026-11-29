-- =====================================================================
--  NextPath - Script de datos de prueba (seed)
--  Base de datos: nextpath (MySQL 8)  |  Generado desde la fake API
--  Ejecutar DESPUÉS de aplicar las migraciones (dotnet ef database update).
--  ⚠  Vacía las tablas de la app antes de insertar (no toca __EFMigrationsHistory).
--  Todas las cuentas usan la contraseña: 123456
-- =====================================================================
USE `nextpath`;
SET NAMES utf8mb4;
SET FOREIGN_KEY_CHECKS = 0;

TRUNCATE TABLE `session_participants`;
TRUNCATE TABLE `sessions`;
TRUNCATE TABLE `comments`;
TRUNCATE TABLE `forum_threads`;
TRUNCATE TABLE `community_members`;
TRUNCATE TABLE `interest_communities`;
TRUNCATE TABLE `career_matches`;
TRUNCATE TABLE `test_answers`;
TRUNCATE TABLE `test_results`;
TRUNCATE TABLE `question_options`;
TRUNCATE TABLE `test_questions`;
TRUNCATE TABLE `assessment_versions`;
TRUNCATE TABLE `vocational_tests`;
TRUNCATE TABLE `favorite_careers`;
TRUNCATE TABLE `careers`;
TRUNCATE TABLE `student_tasks`;
TRUNCATE TABLE `professional_observations`;
TRUNCATE TABLE `historical_profiles`;
TRUNCATE TABLE `student_groups`;
TRUNCATE TABLE `vocational_reports`;
TRUNCATE TABLE `group_comparison_reports`;
TRUNCATE TABLE `vocational_resources`;
TRUNCATE TABLE `password_reset_tokens`;
TRUNCATE TABLE `students`;
TRUNCATE TABLE `psychologists`;
TRUNCATE TABLE `users`;

SET FOREIGN_KEY_CHECKS = 1;
START TRANSACTION;

INSERT INTO `users` (`user_id`, `email`, `password_hash`, `role`, `is_session_active`, `created_at`) VALUES
  ('10000000-0000-0000-0000-000000000101', 'joaquin@nextpath.com', '$2b$11$.m7F8GCQSR/QWhPitCfvHOOY3FDqlhvZsyfkbC5wE9.9o8TOv5IoO', 'Student', 0, '2026-09-01 14:00:00'),
  ('10000000-0000-0000-0000-000000000201', 'ernesto.silva@nextpath.com', '$2b$11$.m7F8GCQSR/QWhPitCfvHOOY3FDqlhvZsyfkbC5wE9.9o8TOv5IoO', 'Psychologist', 0, '2026-09-02 14:00:00'),
  ('10000000-0000-0000-0000-000000000202', 'silvia.ramos@nextpath.com', '$2b$11$.m7F8GCQSR/QWhPitCfvHOOY3FDqlhvZsyfkbC5wE9.9o8TOv5IoO', 'Psychologist', 0, '2026-09-03 14:00:00'),
  ('10000000-0000-0000-0000-000000000203', 'diego.torres@nextpath.com', '$2b$11$.m7F8GCQSR/QWhPitCfvHOOY3FDqlhvZsyfkbC5wE9.9o8TOv5IoO', 'Psychologist', 0, '2026-09-04 14:00:00'),
  ('10000000-0000-0000-0000-000000000102', 'camila@nextpath.com', '$2b$11$.m7F8GCQSR/QWhPitCfvHOOY3FDqlhvZsyfkbC5wE9.9o8TOv5IoO', 'Student', 0, '2026-09-05 14:00:00'),
  ('10000000-0000-0000-0000-000000000103', 'sebastian@nextpath.com', '$2b$11$.m7F8GCQSR/QWhPitCfvHOOY3FDqlhvZsyfkbC5wE9.9o8TOv5IoO', 'Student', 0, '2026-09-06 14:00:00'),
  ('10000000-0000-0000-0000-000000000104', 'valeria@nextpath.com', '$2b$11$.m7F8GCQSR/QWhPitCfvHOOY3FDqlhvZsyfkbC5wE9.9o8TOv5IoO', 'Student', 0, '2026-09-07 14:00:00'),
  ('10000000-0000-0000-0000-000000000105', 'diego@nextpath.com', '$2b$11$.m7F8GCQSR/QWhPitCfvHOOY3FDqlhvZsyfkbC5wE9.9o8TOv5IoO', 'Student', 0, '2026-09-08 14:00:00'),
  ('10000000-0000-0000-0000-000000000106', 'lucia@nextpath.com', '$2b$11$.m7F8GCQSR/QWhPitCfvHOOY3FDqlhvZsyfkbC5wE9.9o8TOv5IoO', 'Student', 0, '2026-09-01 14:00:00');

INSERT INTO `psychologists` (`psychologist_id`, `user_id`, `professional_license`, `specialty`, `unique_linking_code`) VALUES
  ('30000000-0000-0000-0000-000000000201', '10000000-0000-0000-0000-000000000201', 'CPsP-24581', 'Orientación vocacional', 'PSY-ERN201'),
  ('30000000-0000-0000-0000-000000000202', '10000000-0000-0000-0000-000000000202', 'CPsP-31877', 'Psicología educativa', 'PSY-SIL202'),
  ('30000000-0000-0000-0000-000000000203', '10000000-0000-0000-0000-000000000203', 'CPsP-19044', 'Psicología organizacional', 'PSY-DTO203');

INSERT INTO `students` (`student_id`, `user_id`, `school_or_university`, `current_cycle`, `linked_psychologist_code`) VALUES
  ('20000000-0000-0000-0000-000000000101', '10000000-0000-0000-0000-000000000101', 'Colegio Santa María Marianistas', '5to de secundaria', 'PSY-ERN201'),
  ('20000000-0000-0000-0000-000000000102', '10000000-0000-0000-0000-000000000102', 'Colegio San Agustín', '5to de secundaria', 'PSY-ERN201'),
  ('20000000-0000-0000-0000-000000000103', '10000000-0000-0000-0000-000000000103', 'I.E. Ricardo Palma', '4to de secundaria', 'PSY-ERN201'),
  ('20000000-0000-0000-0000-000000000104', '10000000-0000-0000-0000-000000000104', 'Colegio Trener', '5to de secundaria', 'PSY-ERN201'),
  ('20000000-0000-0000-0000-000000000105', '10000000-0000-0000-0000-000000000105', 'Colegio Markham', '5to de secundaria', 'PSY-ERN201'),
  ('20000000-0000-0000-0000-000000000106', '10000000-0000-0000-0000-000000000106', 'Universidad Peruana de Ciencias Aplicadas', '1er ciclo', 'PSY-ERN201');

INSERT INTO `vocational_tests` (`id`, `title`, `short_name`, `headline`, `description`, `instructions`, `type`, `featured`, `order`, `version`, `duration_minutes`) VALUES
  ('40000000-0000-0000-0000-000000000001', 'Test NextPath(IA)', 'Test IA NextPath', 'TEST VOCACIONAL NEXT PATH(IA)', 'Evaluación inteligente adaptativa que analiza tus respuestas en tiempo real para generar un perfil de afinidad vocacional preciso y recomendaciones personalizadas de carrera.', 'Responde las siguientes preguntas abiertas con sinceridad. La IA procesará tus respuestas para crear tu perfil.', 'Open', 1, 1, '1.0', 15),
  ('40000000-0000-0000-0000-000000000002', 'Test de Holland', 'Test Holland', 'TEST DE HOLLAND', 'Evalúa tus intereses vocacionales en 6 áreas clave: Realista, Investigador, Artístico, Social, Emprendedor y Convencional.', 'Elige la opción con la que más te identificas en cada situación.', 'Choice', 0, 2, '2.0', 20),
  ('40000000-0000-0000-0000-000000000003', 'Test de Aptitudes Diferenciales', 'Test Aptitudes diferenciales', 'TEST DE APTITUDES DIFERENCIALES', 'Mide tus capacidades de razonamiento verbal, numérico, espacial y abstracto para identificar tus principales fortalezas intelectuales.', 'Selecciona la tarea que te resulta más sencilla de resolver.', 'Choice', 0, 3, '1.0', 25),
  ('40000000-0000-0000-0000-000000000004', '16Personalities', 'Test 16Personalities', 'TEST 16PERSONALITIES', 'Descubre tu tipo de personalidad de 4 letras para comprender cómo tomas decisiones y te relacionas en ambientes de trabajo.', 'Elige la afirmación que mejor describe cómo actúas normalmente.', 'Choice', 0, 4, '1.0', 12),
  ('40000000-0000-0000-0000-000000000005', 'Test de Kuder', 'Test Kuder', 'TEST DE KUDER', 'Analiza tus preferencias ocupacionales en áreas de servicio social, persuasivo, literario, musical y gestión administrativa.', 'Indica qué actividad preferirías realizar en cada grupo.', 'Choice', 0, 5, '1.0', 18);

INSERT INTO `test_questions` (`id`, `vocational_test_id`, `assessment_version_id`, `order`, `type`, `text`, `area`, `placeholder`, `blueprint_dimension`, `indicator`) VALUES
  ('50000000-0000-0000-0000-000000000001', '40000000-0000-0000-0000-000000000001', NULL, 1, 'Open', '¿Qué tipo de actividades disfrutas hacer en tu tiempo libre y por qué te gustan?', 'Artistic', 'Escribe tu respuesta aquí...', NULL, NULL),
  ('50000000-0000-0000-0000-000000000002', '40000000-0000-0000-0000-000000000001', NULL, 2, 'Open', 'Describe un proyecto o trabajo escolar del que te sientas orgulloso. ¿Qué rol cumpliste en él?', 'Enterprising', 'Escribe tu respuesta aquí...', NULL, NULL),
  ('50000000-0000-0000-0000-000000000003', '40000000-0000-0000-0000-000000000001', NULL, 3, 'Open', 'Si pudieras resolver un problema de tu comunidad, ¿cuál sería y cómo lo harías?', 'Social', 'Escribe tu respuesta aquí...', NULL, NULL),
  ('50000000-0000-0000-0000-000000000004', '40000000-0000-0000-0000-000000000001', NULL, 4, 'Open', '¿Qué cursos del colegio te resultan más interesantes o fáciles? ¿Por qué?', 'Investigative', 'Escribe tu respuesta aquí...', NULL, NULL),
  ('50000000-0000-0000-0000-000000000005', '40000000-0000-0000-0000-000000000001', NULL, 5, 'Open', 'Imagina tu día ideal de trabajo dentro de 10 años. ¿Qué estás haciendo y dónde?', 'Artistic', 'Escribe tu respuesta aquí...', NULL, NULL),
  ('50000000-0000-0000-0000-000000000006', '40000000-0000-0000-0000-000000000001', NULL, 6, 'Open', '¿Prefieres trabajar solo o en equipo? Cuéntanos una experiencia que lo demuestre.', 'Social', 'Escribe tu respuesta aquí...', NULL, NULL),
  ('50000000-0000-0000-0000-000000000007', '40000000-0000-0000-0000-000000000002', NULL, 1, 'Choice', '¿Qué actividad preferirías realizar un sábado por la mañana?', NULL, '', NULL, NULL),
  ('50000000-0000-0000-0000-000000000008', '40000000-0000-0000-0000-000000000002', NULL, 2, 'Choice', 'En un trabajo grupal, ¿qué rol asumes con más naturalidad?', NULL, '', NULL, NULL),
  ('50000000-0000-0000-0000-000000000009', '40000000-0000-0000-0000-000000000002', NULL, 3, 'Choice', '¿Qué sección de una revista leerías primero?', NULL, '', NULL, NULL),
  ('50000000-0000-0000-0000-000000000010', '40000000-0000-0000-0000-000000000002', NULL, 4, 'Choice', '¿Qué te gustaría que digan de tu trabajo?', NULL, '', NULL, NULL),
  ('50000000-0000-0000-0000-000000000011', '40000000-0000-0000-0000-000000000002', NULL, 5, 'Choice', '¿Qué entorno de trabajo prefieres?', NULL, '', NULL, NULL),
  ('50000000-0000-0000-0000-000000000012', '40000000-0000-0000-0000-000000000003', NULL, 1, 'Choice', '¿Qué tipo de ejercicio resuelves con mayor facilidad?', NULL, '', NULL, NULL),
  ('50000000-0000-0000-0000-000000000013', '40000000-0000-0000-0000-000000000003', NULL, 2, 'Choice', 'Cuando estudias, ¿qué estrategia te funciona mejor?', NULL, '', NULL, NULL),
  ('50000000-0000-0000-0000-000000000014', '40000000-0000-0000-0000-000000000003', NULL, 3, 'Choice', '¿En qué tipo de prueba sueles obtener mejores resultados?', NULL, '', NULL, NULL),
  ('50000000-0000-0000-0000-000000000015', '40000000-0000-0000-0000-000000000003', NULL, 4, 'Choice', 'Ante un problema nuevo, tu primera reacción es…', NULL, '', NULL, NULL),
  ('50000000-0000-0000-0000-000000000016', '40000000-0000-0000-0000-000000000003', NULL, 5, 'Choice', '¿Qué habilidad te gustaría seguir desarrollando?', NULL, '', NULL, NULL),
  ('50000000-0000-0000-0000-000000000017', '40000000-0000-0000-0000-000000000004', NULL, 1, 'Choice', 'En una reunión social, normalmente…', NULL, '', NULL, NULL),
  ('50000000-0000-0000-0000-000000000018', '40000000-0000-0000-0000-000000000004', NULL, 2, 'Choice', 'Cuando tomas una decisión importante, priorizas…', NULL, '', NULL, NULL),
  ('50000000-0000-0000-0000-000000000019', '40000000-0000-0000-0000-000000000004', NULL, 3, 'Choice', 'Tu forma de organizar tus tareas es…', NULL, '', NULL, NULL),
  ('50000000-0000-0000-0000-000000000020', '40000000-0000-0000-0000-000000000004', NULL, 4, 'Choice', '¿Qué te motiva más en un proyecto?', NULL, '', NULL, NULL),
  ('50000000-0000-0000-0000-000000000021', '40000000-0000-0000-0000-000000000004', NULL, 5, 'Choice', 'Tus amigos te describirían como…', NULL, '', NULL, NULL),
  ('50000000-0000-0000-0000-000000000022', '40000000-0000-0000-0000-000000000005', NULL, 1, 'Choice', '¿Qué actividad preferirías?', NULL, '', NULL, NULL),
  ('50000000-0000-0000-0000-000000000023', '40000000-0000-0000-0000-000000000005', NULL, 2, 'Choice', 'Si trabajaras en una empresa, elegirías el área de…', NULL, '', NULL, NULL),
  ('50000000-0000-0000-0000-000000000024', '40000000-0000-0000-0000-000000000005', NULL, 3, 'Choice', '¿Qué curso extracurricular tomarías?', NULL, '', NULL, NULL),
  ('50000000-0000-0000-0000-000000000025', '40000000-0000-0000-0000-000000000005', NULL, 4, 'Choice', '¿Qué te resulta más satisfactorio?', NULL, '', NULL, NULL),
  ('50000000-0000-0000-0000-000000000026', '40000000-0000-0000-0000-000000000005', NULL, 5, 'Choice', '¿Qué tipo de voluntariado elegirías?', NULL, '', NULL, NULL);

INSERT INTO `question_options` (`code`, `text`, `area`, `test_question_id`) VALUES
  ('o1', 'Diseñar el afiche de un evento', 'Artistic', '50000000-0000-0000-0000-000000000007'),
  ('o2', 'Ayudar como voluntario en tu comunidad', 'Social', '50000000-0000-0000-0000-000000000007'),
  ('o3', 'Investigar cómo funciona un aparato', 'Investigative', '50000000-0000-0000-0000-000000000007'),
  ('o4', 'Organizar una feria y conseguir auspiciadores', 'Enterprising', '50000000-0000-0000-0000-000000000007'),
  ('o5', 'Ordenar y clasificar tu biblioteca personal', 'Conventional', '50000000-0000-0000-0000-000000000007'),
  ('o1', 'Encargarme de la presentación visual', 'Artistic', '50000000-0000-0000-0000-000000000008'),
  ('o2', 'Mediar y escuchar a todos', 'Social', '50000000-0000-0000-0000-000000000008'),
  ('o3', 'Buscar y analizar la información', 'Investigative', '50000000-0000-0000-0000-000000000008'),
  ('o4', 'Liderar y repartir las tareas', 'Enterprising', '50000000-0000-0000-0000-000000000008'),
  ('o5', 'Revisar formato, fechas y entregables', 'Conventional', '50000000-0000-0000-0000-000000000008'),
  ('o1', 'Arte, diseño y fotografía', 'Artistic', '50000000-0000-0000-0000-000000000009'),
  ('o2', 'Historias de personas que ayudan a otros', 'Social', '50000000-0000-0000-0000-000000000009'),
  ('o3', 'Ciencia y tecnología', 'Investigative', '50000000-0000-0000-0000-000000000009'),
  ('o4', 'Negocios y emprendimiento', 'Enterprising', '50000000-0000-0000-0000-000000000009'),
  ('o5', 'Finanzas personales', 'Conventional', '50000000-0000-0000-0000-000000000009'),
  ('o1', 'Que es original y creativo', 'Artistic', '50000000-0000-0000-0000-000000000010'),
  ('o2', 'Que mejora la vida de las personas', 'Social', '50000000-0000-0000-0000-000000000010'),
  ('o3', 'Que es riguroso y bien fundamentado', 'Investigative', '50000000-0000-0000-0000-000000000010'),
  ('o4', 'Que genera resultados e impacto', 'Enterprising', '50000000-0000-0000-0000-000000000010'),
  ('o5', 'Que es ordenado y confiable', 'Conventional', '50000000-0000-0000-0000-000000000010'),
  ('o1', 'Un estudio creativo', 'Artistic', '50000000-0000-0000-0000-000000000011'),
  ('o2', 'Un colegio o centro comunitario', 'Social', '50000000-0000-0000-0000-000000000011'),
  ('o3', 'Un laboratorio', 'Investigative', '50000000-0000-0000-0000-000000000011'),
  ('o4', 'Una startup en crecimiento', 'Enterprising', '50000000-0000-0000-0000-000000000011'),
  ('o5', 'Una oficina bien organizada', 'Conventional', '50000000-0000-0000-0000-000000000011'),
  ('o1', 'Rotar mentalmente figuras en 3D', 'Artistic', '50000000-0000-0000-0000-000000000012'),
  ('o2', 'Comprender textos y emociones de personajes', 'Social', '50000000-0000-0000-0000-000000000012'),
  ('o3', 'Encontrar el patrón en una serie de números', 'Investigative', '50000000-0000-0000-0000-000000000012'),
  ('o4', 'Argumentar para convencer a otros', 'Enterprising', '50000000-0000-0000-0000-000000000012'),
  ('o5', 'Detectar errores en una tabla de datos', 'Conventional', '50000000-0000-0000-0000-000000000012'),
  ('o1', 'Mapas visuales y esquemas de colores', 'Artistic', '50000000-0000-0000-0000-000000000013'),
  ('o2', 'Explicar el tema a un compañero', 'Social', '50000000-0000-0000-0000-000000000013'),
  ('o3', 'Resolver muchos ejercicios', 'Investigative', '50000000-0000-0000-0000-000000000013'),
  ('o4', 'Debatir en grupo', 'Enterprising', '50000000-0000-0000-0000-000000000013'),
  ('o5', 'Resúmenes ordenados y fichas', 'Conventional', '50000000-0000-0000-0000-000000000013'),
  ('o1', 'Dibujo técnico y razonamiento espacial', 'Artistic', '50000000-0000-0000-0000-000000000014'),
  ('o2', 'Comprensión lectora', 'Social', '50000000-0000-0000-0000-000000000014'),
  ('o3', 'Matemática y lógica', 'Investigative', '50000000-0000-0000-0000-000000000014'),
  ('o4', 'Exposiciones orales', 'Enterprising', '50000000-0000-0000-0000-000000000014'),
  ('o5', 'Ortografía y precisión', 'Conventional', '50000000-0000-0000-0000-000000000014'),
  ('o1', 'Imaginar soluciones poco comunes', 'Artistic', '50000000-0000-0000-0000-000000000015'),
  ('o2', 'Preguntar a quién afecta y cómo se siente', 'Social', '50000000-0000-0000-0000-000000000015'),
  ('o3', 'Descomponerlo en partes y analizarlo', 'Investigative', '50000000-0000-0000-0000-000000000015'),
  ('o4', 'Decidir rápido y actuar', 'Enterprising', '50000000-0000-0000-0000-000000000015'),
  ('o5', 'Seguir un procedimiento paso a paso', 'Conventional', '50000000-0000-0000-0000-000000000015'),
  ('o1', 'Ilustración digital', 'Artistic', '50000000-0000-0000-0000-000000000016'),
  ('o2', 'Comunicación empática', 'Social', '50000000-0000-0000-0000-000000000016'),
  ('o3', 'Programación y análisis', 'Investigative', '50000000-0000-0000-0000-000000000016'),
  ('o4', 'Negociación', 'Enterprising', '50000000-0000-0000-0000-000000000016'),
  ('o5', 'Gestión de información', 'Conventional', '50000000-0000-0000-0000-000000000016'),
  ('o1', 'Observo detalles y busco inspiración', 'Artistic', '50000000-0000-0000-0000-000000000017'),
  ('o2', 'Converso con muchas personas', 'Social', '50000000-0000-0000-0000-000000000017'),
  ('o3', 'Me quedo en conversaciones profundas', 'Investigative', '50000000-0000-0000-0000-000000000017'),
  ('o4', 'Propongo planes al grupo', 'Enterprising', '50000000-0000-0000-0000-000000000017'),
  ('o5', 'Prefiero que todo esté planificado', 'Conventional', '50000000-0000-0000-0000-000000000017'),
  ('o1', 'Lo que te hace sentir auténtico', 'Artistic', '50000000-0000-0000-0000-000000000018'),
  ('o2', 'El bienestar de los demás', 'Social', '50000000-0000-0000-0000-000000000018'),
  ('o3', 'La lógica y los datos', 'Investigative', '50000000-0000-0000-0000-000000000018'),
  ('o4', 'La oportunidad y el riesgo', 'Enterprising', '50000000-0000-0000-0000-000000000018'),
  ('o5', 'Las reglas y la estabilidad', 'Conventional', '50000000-0000-0000-0000-000000000018'),
  ('o1', 'Flexible e intuitiva', 'Artistic', '50000000-0000-0000-0000-000000000019'),
  ('o2', 'Coordinada con otras personas', 'Social', '50000000-0000-0000-0000-000000000019'),
  ('o3', 'Por prioridad según su complejidad', 'Investigative', '50000000-0000-0000-0000-000000000019'),
  ('o4', 'Por metas y resultados', 'Enterprising', '50000000-0000-0000-0000-000000000019'),
  ('o5', 'Con agenda y listas detalladas', 'Conventional', '50000000-0000-0000-0000-000000000019'),
  ('o1', 'Expresar ideas nuevas', 'Artistic', '50000000-0000-0000-0000-000000000020'),
  ('o2', 'Trabajar con un buen equipo', 'Social', '50000000-0000-0000-0000-000000000020'),
  ('o3', 'Aprender algo complejo', 'Investigative', '50000000-0000-0000-0000-000000000020'),
  ('o4', 'Ganar y destacar', 'Enterprising', '50000000-0000-0000-0000-000000000020'),
  ('o5', 'Terminarlo sin errores', 'Conventional', '50000000-0000-0000-0000-000000000020'),
  ('o1', 'Creativo', 'Artistic', '50000000-0000-0000-0000-000000000021'),
  ('o2', 'Empático', 'Social', '50000000-0000-0000-0000-000000000021'),
  ('o3', 'Curioso', 'Investigative', '50000000-0000-0000-0000-000000000021'),
  ('o4', 'Líder', 'Enterprising', '50000000-0000-0000-0000-000000000021'),
  ('o5', 'Responsable', 'Conventional', '50000000-0000-0000-0000-000000000021'),
  ('o1', 'Componer música o escribir historias', 'Artistic', '50000000-0000-0000-0000-000000000022'),
  ('o2', 'Enseñar a niños', 'Social', '50000000-0000-0000-0000-000000000022'),
  ('o3', 'Hacer experimentos', 'Investigative', '50000000-0000-0000-0000-000000000022'),
  ('o4', 'Vender un producto propio', 'Enterprising', '50000000-0000-0000-0000-000000000022'),
  ('o5', 'Llevar la contabilidad de un negocio', 'Conventional', '50000000-0000-0000-0000-000000000022'),
  ('o1', 'Diseño y marca', 'Artistic', '50000000-0000-0000-0000-000000000023'),
  ('o2', 'Recursos humanos', 'Social', '50000000-0000-0000-0000-000000000023'),
  ('o3', 'Investigación y desarrollo', 'Investigative', '50000000-0000-0000-0000-000000000023'),
  ('o4', 'Ventas y marketing', 'Enterprising', '50000000-0000-0000-0000-000000000023'),
  ('o5', 'Administración y finanzas', 'Conventional', '50000000-0000-0000-0000-000000000023'),
  ('o1', 'Fotografía', 'Artistic', '50000000-0000-0000-0000-000000000024'),
  ('o2', 'Primeros auxilios', 'Social', '50000000-0000-0000-0000-000000000024'),
  ('o3', 'Robótica', 'Investigative', '50000000-0000-0000-0000-000000000024'),
  ('o4', 'Oratoria', 'Enterprising', '50000000-0000-0000-0000-000000000024'),
  ('o5', 'Excel avanzado', 'Conventional', '50000000-0000-0000-0000-000000000024'),
  ('o1', 'Ver terminada una obra propia', 'Artistic', '50000000-0000-0000-0000-000000000025'),
  ('o2', 'Recibir el agradecimiento de alguien', 'Social', '50000000-0000-0000-0000-000000000025'),
  ('o3', 'Resolver un problema difícil', 'Investigative', '50000000-0000-0000-0000-000000000025'),
  ('o4', 'Cerrar un buen trato', 'Enterprising', '50000000-0000-0000-0000-000000000025'),
  ('o5', 'Ver todo ordenado y al día', 'Conventional', '50000000-0000-0000-0000-000000000025'),
  ('o1', 'Pintar murales en el barrio', 'Artistic', '50000000-0000-0000-0000-000000000026'),
  ('o2', 'Acompañar a adultos mayores', 'Social', '50000000-0000-0000-0000-000000000026'),
  ('o3', 'Medir la calidad del agua', 'Investigative', '50000000-0000-0000-0000-000000000026'),
  ('o4', 'Organizar una colecta', 'Enterprising', '50000000-0000-0000-0000-000000000026'),
  ('o5', 'Registrar donaciones e inventario', 'Conventional', '50000000-0000-0000-0000-000000000026');

INSERT INTO `test_results` (`id`, `student_id`, `vocational_test_id`, `version`, `status`, `summary`, `score_artistic`, `score_social`, `score_investigative`, `score_enterprising`, `score_conventional`, `completed_at`, `assessment_version_id`, `created_at`, `updated_at`) VALUES
  ('60000000-0000-0000-0000-000000000001', '20000000-0000-0000-0000-000000000101', '40000000-0000-0000-0000-000000000001', '1.0', 'Completed', 'Creación de perfil de intereses', 92, 74, 58, 48, 36, '2026-09-11 15:30:00.000000', NULL, '2026-09-11 15:00:00', '2026-09-11 15:30:00'),
  ('60000000-0000-0000-0000-000000000002', '20000000-0000-0000-0000-000000000101', '40000000-0000-0000-0000-000000000002', '2.0', 'Completed', 'Perfil Holland: Artístico - Social', 88, 70, 60, 52, 40, '2026-09-12 15:30:00.000000', NULL, '2026-09-12 15:00:00', '2026-09-12 15:30:00'),
  ('60000000-0000-0000-0000-000000000003', '20000000-0000-0000-0000-000000000101', '40000000-0000-0000-0000-000000000003', '1.0', 'Pending', 'Evaluación en progreso', 0, 0, 0, 0, 0, NULL, NULL, '2026-09-21 15:00:00', '2026-09-21 15:30:00'),
  ('60000000-0000-0000-0000-000000000004', '20000000-0000-0000-0000-000000000102', '40000000-0000-0000-0000-000000000001', '1.0', 'Completed', 'Perfil Social - Artístico', 72, 90, 60, 55, 45, '2026-09-15 15:30:00.000000', NULL, '2026-09-15 15:00:00', '2026-09-15 15:30:00'),
  ('60000000-0000-0000-0000-000000000005', '20000000-0000-0000-0000-000000000102', '40000000-0000-0000-0000-000000000002', '2.0', 'Completed', 'Perfil Holland: Social - Artístico', 70, 88, 62, 54, 46, '2026-09-21 15:30:00.000000', NULL, '2026-09-21 15:00:00', '2026-09-21 15:30:00'),
  ('60000000-0000-0000-0000-000000000006', '20000000-0000-0000-0000-000000000102', '40000000-0000-0000-0000-000000000005', '1.0', 'Completed', 'Preferencia por servicio social', 68, 86, 58, 60, 44, '2026-09-25 15:30:00.000000', NULL, '2026-09-25 15:00:00', '2026-09-25 15:30:00'),
  ('60000000-0000-0000-0000-000000000007', '20000000-0000-0000-0000-000000000102', '40000000-0000-0000-0000-000000000004', '1.0', 'Completed', 'Personalidad ENFJ', 66, 90, 57, 58, 48, '2026-09-28 15:30:00.000000', NULL, '2026-09-28 15:00:00', '2026-09-28 15:30:00'),
  ('60000000-0000-0000-0000-000000000008', '20000000-0000-0000-0000-000000000104', '40000000-0000-0000-0000-000000000005', '1.0', 'Completed', 'Preferencia persuasiva', 58, 62, 50, 76, 66, '2026-10-05 15:30:00.000000', NULL, '2026-10-05 15:00:00', '2026-10-05 15:30:00'),
  ('60000000-0000-0000-0000-000000000009', '20000000-0000-0000-0000-000000000105', '40000000-0000-0000-0000-000000000001', '1.0', 'Completed', 'Perfil Investigador - Convencional', 46, 40, 92, 58, 70, '2026-09-10 15:30:00.000000', NULL, '2026-09-10 15:00:00', '2026-09-10 15:30:00'),
  ('60000000-0000-0000-0000-000000000010', '20000000-0000-0000-0000-000000000105', '40000000-0000-0000-0000-000000000002', '2.0', 'Completed', 'Perfil Holland: Investigador', 44, 42, 90, 60, 72, '2026-09-14 15:30:00.000000', NULL, '2026-09-14 15:00:00', '2026-09-14 15:30:00'),
  ('60000000-0000-0000-0000-000000000011', '20000000-0000-0000-0000-000000000105', '40000000-0000-0000-0000-000000000003', '1.0', 'Completed', 'Fortaleza en razonamiento numérico', 48, 40, 94, 56, 68, '2026-10-01 15:30:00.000000', NULL, '2026-10-01 15:00:00', '2026-10-01 15:30:00'),
  ('60000000-0000-0000-0000-000000000012', '20000000-0000-0000-0000-000000000106', '40000000-0000-0000-0000-000000000001', '1.0', 'Completed', 'Perfil Social - Investigador', 50, 92, 72, 48, 40, '2026-09-30 15:30:00.000000', NULL, '2026-09-30 15:00:00', '2026-09-30 15:30:00');

INSERT INTO `career_matches` (`career_id`, `compatibility`, `test_result_id`) VALUES
  ('00000000-0000-0000-0000-000000000001', 92, '60000000-0000-0000-0000-000000000001'),
  ('00000000-0000-0000-0000-000000000002', 88, '60000000-0000-0000-0000-000000000001'),
  ('00000000-0000-0000-0000-000000000003', 86, '60000000-0000-0000-0000-000000000001'),
  ('00000000-0000-0000-0000-000000000004', 84, '60000000-0000-0000-0000-000000000001'),
  ('00000000-0000-0000-0000-000000000005', 78, '60000000-0000-0000-0000-000000000001'),
  ('00000000-0000-0000-0000-000000000006', 64, '60000000-0000-0000-0000-000000000001'),
  ('00000000-0000-0000-0000-000000000001', 92, '60000000-0000-0000-0000-000000000002'),
  ('00000000-0000-0000-0000-000000000002', 88, '60000000-0000-0000-0000-000000000002'),
  ('00000000-0000-0000-0000-000000000003', 86, '60000000-0000-0000-0000-000000000002'),
  ('00000000-0000-0000-0000-000000000004', 84, '60000000-0000-0000-0000-000000000002'),
  ('00000000-0000-0000-0000-000000000005', 77, '60000000-0000-0000-0000-000000000002'),
  ('00000000-0000-0000-0000-000000000006', 66, '60000000-0000-0000-0000-000000000002'),
  ('00000000-0000-0000-0000-000000000004', 93, '60000000-0000-0000-0000-000000000004'),
  ('00000000-0000-0000-0000-000000000005', 90, '60000000-0000-0000-0000-000000000004'),
  ('00000000-0000-0000-0000-000000000002', 86, '60000000-0000-0000-0000-000000000004'),
  ('00000000-0000-0000-0000-000000000003', 86, '60000000-0000-0000-0000-000000000004'),
  ('00000000-0000-0000-0000-000000000001', 82, '60000000-0000-0000-0000-000000000004'),
  ('00000000-0000-0000-0000-000000000006', 74, '60000000-0000-0000-0000-000000000004'),
  ('00000000-0000-0000-0000-000000000004', 93, '60000000-0000-0000-0000-000000000005'),
  ('00000000-0000-0000-0000-000000000005', 90, '60000000-0000-0000-0000-000000000005'),
  ('00000000-0000-0000-0000-000000000002', 86, '60000000-0000-0000-0000-000000000005'),
  ('00000000-0000-0000-0000-000000000003', 86, '60000000-0000-0000-0000-000000000005'),
  ('00000000-0000-0000-0000-000000000001', 82, '60000000-0000-0000-0000-000000000005'),
  ('00000000-0000-0000-0000-000000000006', 75, '60000000-0000-0000-0000-000000000005'),
  ('00000000-0000-0000-0000-000000000004', 94, '60000000-0000-0000-0000-000000000006'),
  ('00000000-0000-0000-0000-000000000005', 88, '60000000-0000-0000-0000-000000000006'),
  ('00000000-0000-0000-0000-000000000002', 86, '60000000-0000-0000-0000-000000000006'),
  ('00000000-0000-0000-0000-000000000003', 85, '60000000-0000-0000-0000-000000000006'),
  ('00000000-0000-0000-0000-000000000001', 82, '60000000-0000-0000-0000-000000000006'),
  ('00000000-0000-0000-0000-000000000006', 74, '60000000-0000-0000-0000-000000000006'),
  ('00000000-0000-0000-0000-000000000004', 92, '60000000-0000-0000-0000-000000000007'),
  ('00000000-0000-0000-0000-000000000005', 89, '60000000-0000-0000-0000-000000000007'),
  ('00000000-0000-0000-0000-000000000002', 85, '60000000-0000-0000-0000-000000000007'),
  ('00000000-0000-0000-0000-000000000003', 83, '60000000-0000-0000-0000-000000000007'),
  ('00000000-0000-0000-0000-000000000001', 81, '60000000-0000-0000-0000-000000000007'),
  ('00000000-0000-0000-0000-000000000006', 74, '60000000-0000-0000-0000-000000000007'),
  ('00000000-0000-0000-0000-000000000002', 83, '60000000-0000-0000-0000-000000000008'),
  ('00000000-0000-0000-0000-000000000004', 83, '60000000-0000-0000-0000-000000000008'),
  ('00000000-0000-0000-0000-000000000006', 80, '60000000-0000-0000-0000-000000000008'),
  ('00000000-0000-0000-0000-000000000001', 79, '60000000-0000-0000-0000-000000000008'),
  ('00000000-0000-0000-0000-000000000003', 79, '60000000-0000-0000-0000-000000000008'),
  ('00000000-0000-0000-0000-000000000005', 76, '60000000-0000-0000-0000-000000000008'),
  ('00000000-0000-0000-0000-000000000006', 98, '60000000-0000-0000-0000-000000000009'),
  ('00000000-0000-0000-0000-000000000003', 83, '60000000-0000-0000-0000-000000000009'),
  ('00000000-0000-0000-0000-000000000002', 75, '60000000-0000-0000-0000-000000000009'),
  ('00000000-0000-0000-0000-000000000005', 75, '60000000-0000-0000-0000-000000000009'),
  ('00000000-0000-0000-0000-000000000004', 73, '60000000-0000-0000-0000-000000000009'),
  ('00000000-0000-0000-0000-000000000001', 69, '60000000-0000-0000-0000-000000000009'),
  ('00000000-0000-0000-0000-000000000006', 96, '60000000-0000-0000-0000-000000000010'),
  ('00000000-0000-0000-0000-000000000003', 82, '60000000-0000-0000-0000-000000000010'),
  ('00000000-0000-0000-0000-000000000002', 75, '60000000-0000-0000-0000-000000000010'),
  ('00000000-0000-0000-0000-000000000005', 75, '60000000-0000-0000-0000-000000000010'),
  ('00000000-0000-0000-0000-000000000004', 74, '60000000-0000-0000-0000-000000000010'),
  ('00000000-0000-0000-0000-000000000001', 69, '60000000-0000-0000-0000-000000000010'),
  ('00000000-0000-0000-0000-000000000006', 98, '60000000-0000-0000-0000-000000000011'),
  ('00000000-0000-0000-0000-000000000003', 84, '60000000-0000-0000-0000-000000000011'),
  ('00000000-0000-0000-0000-000000000002', 76, '60000000-0000-0000-0000-000000000011'),
  ('00000000-0000-0000-0000-000000000005', 76, '60000000-0000-0000-0000-000000000011'),
  ('00000000-0000-0000-0000-000000000004', 73, '60000000-0000-0000-0000-000000000011'),
  ('00000000-0000-0000-0000-000000000001', 70, '60000000-0000-0000-0000-000000000011'),
  ('00000000-0000-0000-0000-000000000005', 98, '60000000-0000-0000-0000-000000000012'),
  ('00000000-0000-0000-0000-000000000004', 86, '60000000-0000-0000-0000-000000000012'),
  ('00000000-0000-0000-0000-000000000003', 81, '60000000-0000-0000-0000-000000000012'),
  ('00000000-0000-0000-0000-000000000006', 78, '60000000-0000-0000-0000-000000000012'),
  ('00000000-0000-0000-0000-000000000001', 77, '60000000-0000-0000-0000-000000000012'),
  ('00000000-0000-0000-0000-000000000002', 77, '60000000-0000-0000-0000-000000000012');

INSERT INTO `test_answers` (`question_id`, `value`, `test_result_id`) VALUES
  ('50000000-0000-0000-0000-000000000001', 'Dibujar, editar fotos y diseñar afiches para eventos del colegio. Me relaja crear algo desde cero.', '60000000-0000-0000-0000-000000000001'),
  ('50000000-0000-0000-0000-000000000002', 'Diseñé la identidad visual de la feria de ciencias: logo, afiches y redes. Fui el encargado de diseño.', '60000000-0000-0000-0000-000000000001'),
  ('50000000-0000-0000-0000-000000000003', 'La falta de áreas verdes; organizaría murales y jornadas de reciclaje con los vecinos.', '60000000-0000-0000-0000-000000000001'),
  ('50000000-0000-0000-0000-000000000004', 'Arte y comunicación; me gusta expresar ideas y siento que avanzo rápido.', '60000000-0000-0000-0000-000000000001'),
  ('50000000-0000-0000-0000-000000000005', 'En un estudio creativo trabajando en branding para marcas peruanas.', '60000000-0000-0000-0000-000000000001'),
  ('50000000-0000-0000-0000-000000000006', 'En equipo; en el proyecto de la feria coordinamos entre cinco y salió muy bien.', '60000000-0000-0000-0000-000000000001');

INSERT INTO `careers` (`id`, `name`, `emoji`, `area`, `image_url`, `short_description`, `description`, `duration_years`, `duration_label`, `semesters`, `modality`, `modality_detail`, `universities`, `field_of_work`, `main_field`, `skills`, `average_salary`, `salary_range`, `employability_rate`, `demand_level`, `base_compatibility`, `profile`, `projection`, `recommendations`, `created_at`, `updated_at`) VALUES
  (1, 'Diseño Gráfico', '🎨', 'Diseño y Arte', '/images/careers/graphic-design.jpg', 'Creación de identidades visuales y material publicitario.', 'Forma profesionales capaces de comunicar ideas visualmente a través de imágenes, tipografía y medios digitales.', 5, '5 años (Licenciatura)', 10, 'Presencial', 'Presencial / Remoto', '[{"name":"Universidad Peruana de Ciencias Aplicadas","acronym":"UPC","studyPlanUrl":"https://www.upc.edu.pe/"},{"name":"Pontificia Universidad Católica del Perú","acronym":"PUCP","studyPlanUrl":"https://www.pucp.edu.pe/"},{"name":"Universidad San Ignacio de Loyola","acronym":"USIL","studyPlanUrl":"https://usil.edu.pe/"}]', '["Agencias de publicidad","Estudios de diseño y branding","Medios de comunicación y editoriales"]', 'Agencias, UX/UI, Branding', '["Creatividad","Manejo de software de diseño","Conocimiento de teoría del color","Trabajo colaborativo"]', '{"min":980,"max":3000}', '{"min":1200,"max":4500}', 85, 'Alta', 80, '{"artistic":95,"social":55,"investigative":45,"enterprising":50,"conventional":35}', '[{"period":"Año 1 - 2","role":"Diseñador Junior","salary":"S/ 2200 - S/ 3200"},{"period":"Año 3 - 5","role":"Diseñador UX / UI Senior","salary":"S/ 4500 - S/ 6000"},{"period":"Año 5 - 8","role":"Diseñador Creativo / Lead UX","salary":"S/ 7500 - S/ 10000"},{"period":"Año 8+","role":"Consultor & Emprendedor Digital","salary":"S/ 12000+"}]', '["Refuerza dominio de herramientas Figma y Suite Adobe durante el año 1 - 2.","Participa en talleres de Comunicación Persuasiva para elevar tu nivel Senior.","Lleva cursos electivos en Gestión de Proyectos Digitales e Inteligencia Artificial."]', '2026-11-29 05:00:00', '2026-11-29 05:00:00'),
  (2, 'Diseño de Interiores', '🏢', 'Diseño y Arte', '/images/careers/interior-design.jpg', 'Planeación de espacios funcionales y estéticos.', 'Prepara profesionales para proyectar espacios interiores que combinan funcionalidad, confort y estética.', 5, '5 años (10 Semestres)', 10, 'Presencial', 'Presencial', '[{"name":"Universidad Peruana de Ciencias Aplicadas","acronym":"UPC","studyPlanUrl":"https://www.upc.edu.pe/"},{"name":"Universidad de Ciencias y Artes de América Latina","acronym":"UCAL","studyPlanUrl":"https://www.ucal.edu.pe/"},{"name":"Toulouse Lautrec","acronym":"Toulouse","studyPlanUrl":"https://www.tls.edu.pe/"}]', '["Estudios de arquitectura","Constructoras e inmobiliarias","Diseño de mobiliario"]', 'Estudios, Arquitectura', '["Visión espacial","Dibujo técnico y modelado 3D","Sensibilidad estética","Gestión de clientes"]', '{"min":1100,"max":3200}', '{"min":1500,"max":4800}', 78, 'Media', 78, '{"artistic":90,"social":50,"investigative":50,"enterprising":55,"conventional":45}', '[{"period":"Año 1 - 2","role":"Asistente de Diseño","salary":"S/ 1800 - S/ 2800"},{"period":"Año 3 - 5","role":"Diseñador de Interiores","salary":"S/ 3500 - S/ 5500"},{"period":"Año 5 - 8","role":"Jefe de Proyectos","salary":"S/ 6500 - S/ 9000"},{"period":"Año 8+","role":"Estudio Propio","salary":"S/ 10000+"}]', '["Domina AutoCAD, SketchUp y renderizado durante los primeros años.","Construye un portafolio con proyectos reales de remodelación.","Especialízate en diseño sostenible y bioclimático."]', '2026-11-29 05:00:00', '2026-11-29 05:00:00'),
  (3, 'Diseño Industrial', '🖥️', 'Diseño y Arte', '/images/careers/industrial-design.jpg', 'Desarrollar productos pensados para ser fabricados en serie por métodos industriales.', 'Integra creatividad, ingeniería y negocio para diseñar productos útiles, fabricables y sostenibles.', 5, '5 años (10 Semestres)', 10, 'Presencial', 'Presencial / Taller', '[{"name":"Pontificia Universidad Católica del Perú","acronym":"PUCP","studyPlanUrl":"https://www.pucp.edu.pe/"},{"name":"Universidad Peruana de Ciencias Aplicadas","acronym":"UPC","studyPlanUrl":"https://www.upc.edu.pe/"},{"name":"Universidad de Ingeniería y Tecnología","acronym":"UTEC","studyPlanUrl":"https://www.utec.edu.pe/"},{"name":"SENATI","acronym":"SENATI","studyPlanUrl":"https://www.senati.edu.pe/"}]', '["Industria manufacturera","Diseño de productos","Innovación y prototipado"]', 'Industria, Productos Tech', '["Pensamiento creativo","Modelado 3D y prototipado","Conocimiento de materiales","Resolución de problemas"]', '{"min":1300,"max":3500}', '{"min":1800,"max":5500}', 88, 'Media', 76, '{"artistic":80,"social":40,"investigative":70,"enterprising":55,"conventional":45}', '[{"period":"Año 1 - 2","role":"Diseñador de Producto Junior","salary":"S/ 2000 - S/ 3000"},{"period":"Año 3 - 5","role":"Diseñador de Producto","salary":"S/ 4000 - S/ 6000"},{"period":"Año 5 - 8","role":"Líder de Innovación","salary":"S/ 7000 - S/ 9500"},{"period":"Año 8+","role":"Director de Diseño","salary":"S/ 11000+"}]', '["Aprende SolidWorks o Fusion 360 y técnicas de prototipado rápido.","Participa en concursos de diseño e innovación.","Complementa con cursos de gestión de la producción."]', '2026-11-29 05:00:00', '2026-11-29 05:00:00'),
  (4, 'Periodismo y Medios Digitales', '🎙️', 'Comunicaciones', '/images/careers/journalism.svg', 'Investigación, redacción y producción de contenidos en medios digitales.', 'Forma comunicadores capaces de investigar, contar historias y producir contenido para medios digitales y tradicionales.', 5, '5 años (Licenciatura)', 10, 'Presencial', 'Presencial / Remoto', '[{"name":"Universidad de Lima","acronym":"ULima","studyPlanUrl":"https://www.ulima.edu.pe/"},{"name":"Pontificia Universidad Católica del Perú","acronym":"PUCP","studyPlanUrl":"https://www.pucp.edu.pe/"},{"name":"Universidad Peruana de Ciencias Aplicadas","acronym":"UPC","studyPlanUrl":"https://www.upc.edu.pe/"}]', '["Medios digitales y prensa","Agencias de contenido","Comunicación corporativa"]', 'Medios, Contenido Digital', '["Redacción","Pensamiento crítico","Producción audiovisual","Investigación"]', '{"min":1025,"max":3000}', '{"min":1200,"max":4000}', 74, 'Media', 74, '{"artistic":75,"social":75,"investigative":60,"enterprising":60,"conventional":35}', '[{"period":"Año 1 - 2","role":"Redactor Digital","salary":"S/ 1500 - S/ 2500"},{"period":"Año 3 - 5","role":"Productor de Contenidos","salary":"S/ 3000 - S/ 4500"},{"period":"Año 5 - 8","role":"Editor / Jefe de Medios","salary":"S/ 5000 - S/ 8000"},{"period":"Año 8+","role":"Director de Comunicaciones","salary":"S/ 9000+"}]', '["Crea un blog o pódcast propio para construir portafolio.","Aprende edición de video y analítica de audiencias.","Haz prácticas en una redacción digital desde el tercer año."]', '2026-11-29 05:00:00', '2026-11-29 05:00:00'),
  (5, 'Psicología', '🧠', 'Ciencias Sociales', '/images/careers/psychology.svg', 'Estudio del comportamiento humano y los procesos mentales.', 'Estudia el comportamiento humano, los procesos cognitivos y el desarrollo emocional para intervenir en salud, educación y organizaciones.', 6, '6 años (Licenciatura)', 12, 'Presencial', 'Presencial', '[{"name":"Pontificia Universidad Católica del Perú","acronym":"PUCP","studyPlanUrl":"https://www.pucp.edu.pe/"},{"name":"Universidad Peruana Cayetano Heredia","acronym":"UPCH","studyPlanUrl":"https://www.cayetano.edu.pe/"},{"name":"Universidad Peruana de Ciencias Aplicadas","acronym":"UPC","studyPlanUrl":"https://www.upc.edu.pe/"}]', '["Psicología clínica","Instituciones educativas","Recursos humanos"]', 'Clínica, Educación, RR.HH.', '["Empatía","Escucha activa","Análisis del comportamiento","Ética profesional"]', '{"min":1200,"max":3500}', '{"min":1500,"max":5000}', 80, 'Alta', 72, '{"artistic":50,"social":95,"investigative":70,"enterprising":45,"conventional":40}', '[{"period":"Año 1 - 2","role":"Psicólogo Asistente","salary":"S/ 1800 - S/ 2600"},{"period":"Año 3 - 5","role":"Psicólogo Clínico / Organizacional","salary":"S/ 3000 - S/ 5000"},{"period":"Año 5 - 8","role":"Especialista","salary":"S/ 5500 - S/ 8000"},{"period":"Año 8+","role":"Consultorio Propio","salary":"S/ 9000+"}]', '["Realiza voluntariados en centros de salud mental.","Elige una especialidad desde el cuarto año.","Planifica una maestría para potenciar tu desarrollo."]', '2026-11-29 05:00:00', '2026-11-29 05:00:00'),
  (6, 'Ingeniería de Software', '💻', 'Tecnología', '/images/careers/software.svg', 'Diseño, desarrollo y mantenimiento de soluciones de software.', 'Forma ingenieros capaces de diseñar, construir y mantener sistemas de software de calidad para problemas reales.', 5, '5 años (10 Semestres)', 10, 'Presencial', 'Presencial / Híbrido', '[{"name":"Universidad Peruana de Ciencias Aplicadas","acronym":"UPC","studyPlanUrl":"https://www.upc.edu.pe/"},{"name":"Universidad de Ingeniería y Tecnología","acronym":"UTEC","studyPlanUrl":"https://www.utec.edu.pe/"},{"name":"Pontificia Universidad Católica del Perú","acronym":"PUCP","studyPlanUrl":"https://www.pucp.edu.pe/"}]', '["Empresas de tecnología","Banca y fintech","Emprendimientos digitales"]', 'Desarrollo, Cloud, IA', '["Pensamiento lógico","Programación","Trabajo en equipo","Aprendizaje continuo"]', '{"min":2500,"max":6000}', '{"min":3000,"max":9000}', 94, 'Alta', 70, '{"artistic":45,"social":40,"investigative":95,"enterprising":55,"conventional":65}', '[{"period":"Año 1 - 2","role":"Desarrollador Junior","salary":"S/ 3000 - S/ 4500"},{"period":"Año 3 - 5","role":"Desarrollador Senior","salary":"S/ 6000 - S/ 9000"},{"period":"Año 5 - 8","role":"Arquitecto de Software","salary":"S/ 10000 - S/ 14000"},{"period":"Año 8+","role":"CTO / Consultor","salary":"S/ 15000+"}]', '["Practica algoritmos y estructuras de datos desde el primer año.","Contribuye a proyectos open source.","Obtén certificaciones en la nube."]', '2026-11-29 05:00:00', '2026-11-29 05:00:00');

INSERT INTO `favorite_careers` (`id`, `student_id`, `career_id`, `created_at`, `updated_at`) VALUES
  (1, '20000000-0000-0000-0000-000000000101', 1, '2026-11-29 05:00:00', '2026-11-29 05:00:00'),
  (2, '20000000-0000-0000-0000-000000000101', 2, '2026-11-29 05:00:00', '2026-11-29 05:00:00'),
  (3, '20000000-0000-0000-0000-000000000101', 3, '2026-11-29 05:00:00', '2026-11-29 05:00:00'),
  (4, '20000000-0000-0000-0000-000000000102', 5, '2026-11-29 05:00:00', '2026-11-29 05:00:00'),
  (5, '20000000-0000-0000-0000-000000000102', 4, '2026-11-29 05:00:00', '2026-11-29 05:00:00'),
  (6, '20000000-0000-0000-0000-000000000102', 1, '2026-11-29 05:00:00', '2026-11-29 05:00:00'),
  (7, '20000000-0000-0000-0000-000000000103', 6, '2026-11-29 05:00:00', '2026-11-29 05:00:00'),
  (8, '20000000-0000-0000-0000-000000000104', 4, '2026-11-29 05:00:00', '2026-11-29 05:00:00'),
  (9, '20000000-0000-0000-0000-000000000104', 2, '2026-11-29 05:00:00', '2026-11-29 05:00:00'),
  (10, '20000000-0000-0000-0000-000000000105', 6, '2026-11-29 05:00:00', '2026-11-29 05:00:00'),
  (11, '20000000-0000-0000-0000-000000000105', 3, '2026-11-29 05:00:00', '2026-11-29 05:00:00'),
  (12, '20000000-0000-0000-0000-000000000105', 1, '2026-11-29 05:00:00', '2026-11-29 05:00:00'),
  (13, '20000000-0000-0000-0000-000000000106', 5, '2026-11-29 05:00:00', '2026-11-29 05:00:00'),
  (14, '20000000-0000-0000-0000-000000000106', 4, '2026-11-29 05:00:00', '2026-11-29 05:00:00');

INSERT INTO `student_tasks` (`id`, `student_id`, `title`, `status`, `due_date`, `display_order`, `created_at`, `updated_at`) VALUES
  (1, '20000000-0000-0000-0000-000000000101', 'Probar Simulador de Futuro de Diseño gráfico', 'Completed', NULL, 1, '2026-11-29 05:00:00', '2026-11-29 05:00:00'),
  (2, '20000000-0000-0000-0000-000000000101', 'Asistir a Sesión de Orientación con Silvia', 'Pending', '2026-09-21', 2, '2026-11-29 05:00:00', '2026-11-29 05:00:00'),
  (3, '20000000-0000-0000-0000-000000000101', 'Registrar carreras en favoritos', 'Completed', NULL, 3, '2026-11-29 05:00:00', '2026-11-29 05:00:00'),
  (4, '20000000-0000-0000-0000-000000000101', 'Revisar Malla de Diseño Gráfico', 'Pending', '2026-10-20', 4, '2026-11-29 05:00:00', '2026-11-29 05:00:00'),
  (5, '20000000-0000-0000-0000-000000000102', 'Comparar mallas de Psicología', 'Completed', NULL, 1, '2026-11-29 05:00:00', '2026-11-29 05:00:00'),
  (6, '20000000-0000-0000-0000-000000000102', 'Asistir a sesión grupal', 'Completed', NULL, 2, '2026-11-29 05:00:00', '2026-11-29 05:00:00'),
  (7, '20000000-0000-0000-0000-000000000102', 'Registrar carreras en favoritos', 'Completed', NULL, 3, '2026-11-29 05:00:00', '2026-11-29 05:00:00'),
  (8, '20000000-0000-0000-0000-000000000103', 'Completar el Test NextPath (IA)', 'Pending', NULL, 1, '2026-11-29 05:00:00', '2026-11-29 05:00:00'),
  (9, '20000000-0000-0000-0000-000000000103', 'Registrar carreras en favoritos', 'Completed', NULL, 2, '2026-11-29 05:00:00', '2026-11-29 05:00:00'),
  (10, '20000000-0000-0000-0000-000000000103', 'Asistir a sesión de orientación', 'Pending', NULL, 3, '2026-11-29 05:00:00', '2026-11-29 05:00:00'),
  (11, '20000000-0000-0000-0000-000000000104', 'Repetir el Test de Holland', 'Pending', NULL, 1, '2026-11-29 05:00:00', '2026-11-29 05:00:00'),
  (12, '20000000-0000-0000-0000-000000000104', 'Registrar carreras en favoritos', 'Completed', NULL, 2, '2026-11-29 05:00:00', '2026-11-29 05:00:00'),
  (13, '20000000-0000-0000-0000-000000000104', 'Revisar resultados con el psicólogo', 'Pending', NULL, 3, '2026-11-29 05:00:00', '2026-11-29 05:00:00'),
  (14, '20000000-0000-0000-0000-000000000105', 'Probar simulador de Ingeniería de Software', 'Completed', NULL, 1, '2026-11-29 05:00:00', '2026-11-29 05:00:00'),
  (15, '20000000-0000-0000-0000-000000000105', 'Registrar carreras en favoritos', 'Completed', NULL, 2, '2026-11-29 05:00:00', '2026-11-29 05:00:00'),
  (16, '20000000-0000-0000-0000-000000000105', 'Revisar malla de Diseño Industrial', 'Pending', NULL, 3, '2026-11-29 05:00:00', '2026-11-29 05:00:00'),
  (17, '20000000-0000-0000-0000-000000000106', 'Revisar malla de Psicología', 'Completed', NULL, 1, '2026-11-29 05:00:00', '2026-11-29 05:00:00'),
  (18, '20000000-0000-0000-0000-000000000106', 'Registrar carreras en favoritos', 'Completed', NULL, 2, '2026-11-29 05:00:00', '2026-11-29 05:00:00'),
  (19, '20000000-0000-0000-0000-000000000106', 'Completar el Test de Holland', 'Pending', NULL, 3, '2026-11-29 05:00:00', '2026-11-29 05:00:00');

INSERT INTO `sessions` (`session_id`, `psychologist_id`, `title`, `scheduled_date_time`, `duration_minutes`, `status`, `notes`, `meet_link`, `session_type`, `group_id`, `grouping_criteria`, `max_participants`, `student_id`, `created_at`, `updated_at`) VALUES
  ('11000000-0000-0000-0000-000000000001', '30000000-0000-0000-0000-000000000201', 'Sesión Individual - Joaquín Silva', '2026-10-15 16:00:00.000000', 60, 'Scheduled', 'Objetivo de la reunión: Evaluar opciones de universidades (UPC, PUCP) y resolver dudas sobre el campo laboral e inserción profesional.', 'https://meet.google.com/abc-defg-hij', 'INDIVIDUAL', NULL, NULL, NULL, '20000000-0000-0000-0000-000000000101', '2026-11-29 05:00:00', '2026-11-29 05:00:00'),
  ('11000000-0000-0000-0000-000000000002', '30000000-0000-0000-0000-000000000203', 'Sesión Individual - Joaquín Silva', '2026-10-22 13:00:00.000000', 60, 'Scheduled', 'Objetivo de la reunión: Revisar los resultados del Test de Holland y definir la segunda opción de carrera.', 'https://meet.google.com/xyz-uvwx-rst', 'INDIVIDUAL', NULL, NULL, NULL, '20000000-0000-0000-0000-000000000101', '2026-11-29 05:00:00', '2026-11-29 05:00:00'),
  ('11000000-0000-0000-0000-000000000003', '30000000-0000-0000-0000-000000000202', 'Sesión Individual - Joaquín Silva', '2026-11-05 15:00:00.000000', 60, 'Scheduled', 'Objetivo de la reunión: Construir el plan de acción para la postulación universitaria.', 'https://meet.google.com/lmn-opqr-stu', 'INDIVIDUAL', NULL, NULL, NULL, '20000000-0000-0000-0000-000000000101', '2026-11-29 05:00:00', '2026-11-29 05:00:00'),
  ('11000000-0000-0000-0000-000000000004', '30000000-0000-0000-0000-000000000201', 'Sesión Grupal #1 - Orientación Creativa', '2026-10-13 16:00:00.000000', 60, 'Scheduled', 'Objetivo de la reunión: Profundizar en la autoevaluación de habilidades y resolver dudas sobre la carrera de Diseño Gráfico y su proyección laboral.', 'https://meet.google.com/grp-defg-hij', 'GROUP', 'A', 'Diseño, Arte y Comunicación', 10, NULL, '2026-11-29 05:00:00', '2026-11-29 05:00:00'),
  ('11000000-0000-0000-0000-000000000005', '30000000-0000-0000-0000-000000000201', 'Sesión Individual - Valeria Mendoza', '2026-10-10 21:00:00.000000', 60, 'Scheduled', 'Objetivo de la reunión: Revisar las respuestas inconsistentes del Test de Kuder y repetir la evaluación.', 'https://meet.google.com/val-ment-kdr', 'INDIVIDUAL', NULL, NULL, NULL, '20000000-0000-0000-0000-000000000104', '2026-11-29 05:00:00', '2026-11-29 05:00:00'),
  ('11000000-0000-0000-0000-000000000006', '30000000-0000-0000-0000-000000000201', 'Sesión Grupal #2 - Orientación Ingeniería', '2026-11-05 15:00:00.000000', 60, 'Scheduled', 'Objetivo de la reunión: Presentar las carreras de ingeniería y ciencias con mayor demanda laboral.', 'https://meet.google.com/ing-grpb-xyz', 'GROUP', 'B', 'Ciencias, Ingeniería y Social', 10, NULL, '2026-11-29 05:00:00', '2026-11-29 05:00:00');

INSERT INTO `session_participants` (`student_id`, `session_id`) VALUES
  ('20000000-0000-0000-0000-000000000101', '11000000-0000-0000-0000-000000000004'),
  ('20000000-0000-0000-0000-000000000102', '11000000-0000-0000-0000-000000000004'),
  ('20000000-0000-0000-0000-000000000105', '11000000-0000-0000-0000-000000000004'),
  ('20000000-0000-0000-0000-000000000103', '11000000-0000-0000-0000-000000000006'),
  ('20000000-0000-0000-0000-000000000104', '11000000-0000-0000-0000-000000000006'),
  ('20000000-0000-0000-0000-000000000106', '11000000-0000-0000-0000-000000000006');

INSERT INTO `interest_communities` (`id`, `name`, `description`) VALUES
  ('70000000-0000-0000-0000-000000000001', 'Futuros Diseñadores UX', 'Espacio para estudiantes interesados en diseño UX/UI, branding y diseño digital.'),
  ('70000000-0000-0000-0000-000000000002', 'Comunicación & Periodismo', 'Comunidad para futuros comunicadores, periodistas y creadores de contenido.'),
  ('70000000-0000-0000-0000-000000000003', 'Tecnología', 'Todo sobre ingeniería de software, programación y carreras tecnológicas.');

INSERT INTO `community_members` (`student_id`, `joined_at`, `community_id`) VALUES
  ('20000000-0000-0000-0000-000000000101', '2026-09-10 10:00:00.000000', '70000000-0000-0000-0000-000000000001'),
  ('20000000-0000-0000-0000-000000000102', '2026-09-11 10:00:00.000000', '70000000-0000-0000-0000-000000000001'),
  ('20000000-0000-0000-0000-000000000101', '2026-09-10 10:00:00.000000', '70000000-0000-0000-0000-000000000002'),
  ('20000000-0000-0000-0000-000000000104', '2026-09-11 10:00:00.000000', '70000000-0000-0000-0000-000000000002'),
  ('20000000-0000-0000-0000-000000000101', '2026-09-10 10:00:00.000000', '70000000-0000-0000-0000-000000000003'),
  ('20000000-0000-0000-0000-000000000105', '2026-09-11 10:00:00.000000', '70000000-0000-0000-0000-000000000003');

INSERT INTO `forum_threads` (`id`, `community_id`, `author_id`, `author_name`, `content`, `comments_count`, `likes_count`, `is_reported`, `report_reason`, `created_at`, `updated_at`) VALUES
  ('80000000-0000-0000-0000-000000000001', '70000000-0000-0000-0000-000000000001', '20000000-0000-0000-0000-000000000102', 'Camila R.', '¿Alguien que haya probado la simulación para Diseño Gráfico?', 2, 14, 0, '', '2026-10-07 18:20:00', '2026-10-07 18:20:00'),
  ('80000000-0000-0000-0000-000000000002', '70000000-0000-0000-0000-000000000003', '20000000-0000-0000-0000-000000000103', 'Sebastián G.', 'Les comparto este recurso de preparación para los test vocacionales.', 1, 21, 0, '', '2026-10-06 12:00:00', '2026-10-06 12:00:00'),
  ('80000000-0000-0000-0000-000000000003', '70000000-0000-0000-0000-000000000002', '20000000-0000-0000-0000-000000000106', 'Lucía M.', 'Ayer tuve mi primera sesión de orientación con el psicólogo Diego. Me ayudó muchísimo a aclarar mi segunda opción de carrera.', 1, 9, 0, '', '2026-10-05 09:30:00', '2026-10-05 09:30:00');

INSERT INTO `comments` (`id`, `forum_thread_id`, `author_name`, `content`, `created_at`, `updated_at`) VALUES
  ('90000000-0000-0000-0000-000000000001', '80000000-0000-0000-0000-000000000001', 'Valeria P.', '¡Sí! Te muestra la línea de tiempo y los salarios estimados, súper útil.', '2026-10-07 19:00:00', '2026-10-07 19:00:00'),
  ('90000000-0000-0000-0000-000000000002', '80000000-0000-0000-0000-000000000001', 'Mateo L.', 'Yo la usé y me ayudó a decidir entre Diseño Gráfico e Interiores.', '2026-10-07 20:10:00', '2026-10-07 20:10:00'),
  ('90000000-0000-0000-0000-000000000003', '80000000-0000-0000-0000-000000000002', 'Andrea C.', '¡Gracias por compartir!', '2026-10-06 13:00:00', '2026-10-06 13:00:00'),
  ('90000000-0000-0000-0000-000000000004', '80000000-0000-0000-0000-000000000003', 'Camila R.', 'Qué bueno, yo tengo mi sesión con él la próxima semana.', '2026-10-05 10:15:00', '2026-10-05 10:15:00');

INSERT INTO `vocational_resources` (`resource_id`, `psychologist_id`, `title`, `category`, `description`, `cover_url`, `file_url`, `created_at`, `updated_at`) VALUES
  ('12000000-0000-0000-0000-000000000001', '30000000-0000-0000-0000-000000000201', 'Orientación vocacional y profesional', 'Guía', 'Guía práctica para acompañar al estudiante en el autoconocimiento y la elección de carrera.', '/images/resources/vocational-guide.svg', '/resources/orientacion-vocacional-y-profesional.pdf', '2025-09-25 09:00:00', '2025-09-25 09:00:00'),
  ('12000000-0000-0000-0000-000000000002', '30000000-0000-0000-0000-000000000201', 'Diseña tu vida', 'Lectura recomendada', 'Ficha de lectura con actividades de diseño de vida aplicadas a la orientación vocacional.', '/images/resources/design-your-life.svg', '/resources/ficha-disena-tu-vida.pdf', '2024-11-30 09:00:00', '2024-11-30 09:00:00'),
  ('12000000-0000-0000-0000-000000000003', '30000000-0000-0000-0000-000000000201', 'El caballero de la armadura oxidada', 'Lectura recomendada', 'Ficha de lectura con preguntas de reflexión sobre autoconocimiento.', '/images/resources/rusty-armour.svg', '/resources/ficha-caballero-armadura-oxidada.pdf', '2025-04-24 09:00:00', '2025-04-24 09:00:00');

INSERT INTO `student_groups` (`id`, `name`, `description`, `psychologist_id`, `created_at`, `updated_at`) VALUES
  (1, 'Grupo A', 'Diseño, Arte y Comunicación', '30000000-0000-0000-0000-000000000201', '2026-11-29 05:00:00', '2026-11-29 05:00:00'),
  (2, 'Grupo B', 'Ciencias, Ingeniería y Social', '30000000-0000-0000-0000-000000000201', '2026-11-29 05:00:00', '2026-11-29 05:00:00');

INSERT INTO `historical_profiles` (`id`, `student_id`, `assigned_psychologist_id`, `group_id`, `observation_summary`, `flags`, `last_activity_at`, `created_at`, `updated_at`) VALUES
  (1, '20000000-0000-0000-0000-000000000101', '30000000-0000-0000-0000-000000000201', 1, 'Indecisión en carreras', '', '2026-10-08 18:00:00', '2026-11-29 05:00:00', '2026-11-29 05:00:00'),
  (2, '20000000-0000-0000-0000-000000000102', '30000000-0000-0000-0000-000000000201', 1, 'Perfil definido', '', '2026-10-07 18:00:00', '2026-11-29 05:00:00', '2026-11-29 05:00:00'),
  (3, '20000000-0000-0000-0000-000000000103', '30000000-0000-0000-0000-000000000201', 2, '', '0,2', '2026-09-24 18:00:00', '2026-11-29 05:00:00', '2026-11-29 05:00:00'),
  (4, '20000000-0000-0000-0000-000000000104', '30000000-0000-0000-0000-000000000201', 2, 'Respuestas inconsistentes', '1,2', '2026-10-05 18:00:00', '2026-11-29 05:00:00', '2026-11-29 05:00:00'),
  (5, '20000000-0000-0000-0000-000000000105', '30000000-0000-0000-0000-000000000201', 1, 'Avance constante', '', '2026-10-06 18:00:00', '2026-11-29 05:00:00', '2026-11-29 05:00:00'),
  (6, '20000000-0000-0000-0000-000000000106', '30000000-0000-0000-0000-000000000201', 2, 'Interés en carreras sociales', '', '2026-10-02 18:00:00', '2026-11-29 05:00:00', '2026-11-29 05:00:00');

INSERT INTO `professional_observations` (`id`, `historical_profile_id`, `student_id`, `psychologist_id`, `observation_text`, `agreements`, `session_date`, `digital_signature`, `created_at`, `updated_at`) VALUES
  (1, 1, '20000000-0000-0000-0000-000000000101', '30000000-0000-0000-0000-000000000201', 'Joaquín muestra fuerte afinidad artística pero duda entre Diseño Gráfico e Interiores.', 'Revisar mallas de ambas carreras y probar el simulador de futuro.', '2026-10-15 16:00:00', 'SIG-PSY201-0001', '2026-11-29 05:00:00', '2026-11-29 05:00:00'),
  (2, 2, '20000000-0000-0000-0000-000000000102', '30000000-0000-0000-0000-000000000201', 'Camila tiene un perfil social muy definido; interés claro en Psicología.', 'Comparar planes de estudio de PUCP y UPCH.', '2026-10-13 16:00:00', 'SIG-PSY201-0002', '2026-11-29 05:00:00', '2026-11-29 05:00:00'),
  (3, 4, '20000000-0000-0000-0000-000000000104', '30000000-0000-0000-0000-000000000201', 'Valeria presenta respuestas inconsistentes en el Test de Kuder.', 'Repetir el Test de Holland y conversar resultados en la próxima sesión.', '2026-10-10 21:00:00', 'SIG-PSY201-0003', '2026-11-29 05:00:00', '2026-11-29 05:00:00'),
  (4, 5, '20000000-0000-0000-0000-000000000105', '30000000-0000-0000-0000-000000000201', 'Diego mantiene un avance constante y un perfil investigador marcado.', 'Explorar Ingeniería de Software y Diseño Industrial como alternativas.', '2026-10-06 16:00:00', 'SIG-PSY201-0004', '2026-11-29 05:00:00', '2026-11-29 05:00:00');

INSERT INTO `vocational_reports` (`id`, `student_id`, `psychologist_id`, `report_type`, `content_summary`, `is_validated_by_psychologist`, `validated_at`, `created_at`, `updated_at`) VALUES
  (1, '20000000-0000-0000-0000-000000000101', '30000000-0000-0000-0000-000000000201', 'Test', 'Perfil Artístico - Social. Carreras afines: Diseño Gráfico (92%), Diseño de Interiores (88%).', 1, '2026-11-29 05:00:00', '2026-11-29 05:00:00', '2026-11-29 05:00:00'),
  (2, '20000000-0000-0000-0000-000000000102', '30000000-0000-0000-0000-000000000201', 'IndividualEvolution', 'Evolución consistente: perfil social estable en 4 evaluaciones.', 1, '2026-11-29 05:00:00', '2026-11-29 05:00:00', '2026-11-29 05:00:00'),
  (3, '20000000-0000-0000-0000-000000000105', '30000000-0000-0000-0000-000000000201', 'Test', 'Perfil Investigador - Convencional. Carrera más afín: Ingeniería de Software (98%).', 0, NULL, '2026-11-29 05:00:00', '2026-11-29 05:00:00');

INSERT INTO `group_comparison_reports` (`id`, `psychologist_id`, `selected_group_ids`, `aggregated_conclusions`, `created_at`, `updated_at`) VALUES
  (1, '30000000-0000-0000-0000-000000000201', '1,2', 'Grupo A concentra perfiles artísticos y sociales; Grupo B muestra mayor dispersión y más alertas de baja participación.', '2026-11-29 05:00:00', '2026-11-29 05:00:00');

COMMIT;
