Quiero preparar una versión completamente estática del sitio web de Baterías Logar para desplegarla en Render como Static Site, sin ejecutar ASP.NET Core, Docker ni ningún servidor backend.

Tu tarea es ANALIZAR EL PROYECTO ACTUAL y generar un único archivo Markdown llamado:

`RENDER_STATIC_EXPORT.md`

Este archivo debe contener absolutamente todas las instrucciones y el código necesarios para que yo pueda construir manualmente la versión estática del sitio, copiando y pegando archivos y carpetas.

**IMPORTANTE: NO MODIFIQUES EL PROYECTO ORIGINAL. NO CREES LOS ARCHIVOS DEL SITIO ESTÁTICO. TU ÚNICO ARCHIVO DE SALIDA DEBE SER RENDER_STATIC_EXPORT.md.**

# 1. Objetivo técnico
El sitio final debe poder alojarse en Render como Static Site.

Esto significa que debe estar compuesto exclusivamente por:

- HTML5.
- CSS3.
- JavaScript del lado del cliente.
- Imágenes.
- Bibliotecas JavaScript y CSS necesarias.
- Archivos de configuración estáticos y SEO.
No debe necesitar:

- ASP.NET Core en ejecución.
- Razor Pages.
- C#.
- .NET Runtime.
- Docker.
- Bases de datos.
- APIs propias.
- Servicios backend.
- Node.js en producción.
- Procesos permanentes.
- Configuración de puertos.
Render debe limitarse a servir los archivos estáticos mediante su CDN.

No quiero una SPA compleja ni una aplicación JavaScript innecesariamente sofisticada. Prefiero páginas HTML independientes, rápidas, indexables por Google y fáciles de mantener.

# 2. Auditoría completa del proyecto
Antes de generar el documento, inspeccioná todo el proyecto actual.

Tomá el estado actual del repositorio como fuente de verdad, incluyendo cualquier modificación reciente.

Analizá especialmente:

- Todas las páginas Razor existentes.
- Layout y navegación.
- CSS.
- JavaScript.
- Bootstrap.
- jQuery, si realmente se utiliza.
- Todas las imágenes.
- Logotipo.
- Favicon.
- Contenido comercial.
- Enlaces internos.
- Enlaces externos.
- Formularios.
- Metadata SEO.
- Política de privacidad.
No te limites a mirar los nombres de los archivos. Verificá sus referencias y su contenido.

Identificá:

- Recursos inexistentes.
- Imágenes duplicadas.
- Enlaces rotos.
- Dependencias innecesarias.
- Código que dependa del servidor.
- Funciones que necesitan reemplazarse para trabajar en una web estática.
No inventes recursos gráficos ni hagas referencias a imágenes que no existen.

# 3. Conversión de Razor Pages a HTML estático
Convertí conceptualmente todas las páginas necesarias a documentos HTML independientes.

El resultado no debe contener sintaxis Razor ni componentes propios de ASP.NET.

Eliminar de los HTML:

- @page
- @model
- @ViewData
- @Url.Content
- @RenderBody
- @RenderSectionAsync
- asp-page
- asp-area
- asp-append-version
- Cualquier otro Tag Helper.
Todo debe quedar resuelto en HTML, CSS y JavaScript.

El encabezado, la navegación y el footer deben estar incorporados en cada página para que funcione de manera independiente.

No utilizar JavaScript para simular un servidor ni para construir toda la página dinámicamente. El contenido principal debe estar presente directamente en el HTML.

Utilizar enlaces entre páginas estáticas que funcionen correctamente en Render y también en una prueba local.

# 4. Arquitectura de páginas
Los enlaces de navegación deben funcionar correctamente desde cualquier profundidad de directorio.

# 5. Identidad visual
Respetar estrictamente la identidad original de Baterías Logar.

El logotipo original está en:

`wwwroot/img/logo_logar.png`

No reemplazar esta identidad por azul, celeste, verde o turquesa.

No crear una página genérica de venta de baterías. El sitio debe conservar una identidad reconocible de Baterías Logar.

# 6. Información comercial obligatoria
Toda la información debe respetar los datos conocidos de la empresa.

## Identidad
Baterías Logar.

Necesito que reemplaces "Más de 60 años de experiencia en el rubro." por "Más de 70". Son mas de 70 los años de experiencia en el rubro.

Fabricación personalizada de baterías industriales y comercialización de baterías convencionales y especiales.

## Actividad comercial
Logar comercializa baterías para:

- Automotores.
- Camionetas.
- Motocicletas.
- Vehículos pesados.
- Aplicaciones industriales.
- Equipos de tracción.
- Sistemas estacionarios.
- Ciclo profundo.
- Náutica y otras aplicaciones especiales.
En la parte industrial fabrica baterías personalizadas y a medida según los requerimientos de los equipos.

No afirmar que fabrica todas las baterías convencionales de automotores y motos. En esos segmentos principalmente comercializa baterías.

# 8. Imágenes y recursos existentes
Es fundamental reutilizar las fotografías reales del proyecto.

Inspeccioná todas las imágenes de:

`wwwroot/img/`

Necesito que cambies el
`wwwroot/favicon.ico`
por una versión mas pequeña y optimizada del logo de BateriasLogar ubicado en la navbar.

Verificá nuevamente que cada archivo exista en el repositorio actual antes de incluirlo en el inventario.

Seleccioná las fotografías adecuadas para cada sección.

No utilices referencias a imágenes inexistentes, como las antiguas imágenes de carrusel carrousel1.jpg, carrousel2.jpg y carrousel3.jpg si siguen sin estar disponibles.

No incrustes imágenes en Base64 dentro del HTML ni dentro del Markdown.

Las imágenes se copiarán manualmente desde sus ubicaciones originales.

En el documento Markdown indicá exactamente:

- Ruta original.
- Nombre del archivo.
- Ruta de destino.
- Página o componente en el que se utiliza.
- Si es obligatorio u opcional.
Si existen imágenes duplicadas o variantes, recomendá cuál utilizar y justificá brevemente la elección.

No reemplaces fotografías reales por imágenes genéricas de Internet.

# 9. Bootstrap y bibliotecas externas
El proyecto original ya incluye Bootstrap en:

`wwwroot/lib/bootstrap/dist/`

La versión identificada en el proyecto original es Bootstrap 5.1.0.

Evaluá qué dependencias son realmente necesarias.

Preferentemente:

- Utilizar Bootstrap CSS local.
- Utilizar bootstrap.bundle.min.js local si se necesitan componentes interactivos.
- No incorporar jQuery si no es necesario.
- Preferir JavaScript nativo para las interacciones propias.
- No incorporar bibliotecas pesadas innecesarias.
No hace falta incluir Bootstrap completo dentro del Markdown.

En cambio, indicá qué archivos binarios debo copiar, desde qué directorio original y hacia qué directorio nuevo.

Por ejemplo:

Origen:
`wwwroot/lib/bootstrap/dist/css/bootstrap.min.css`

Destino:
`render-static/assets/vendor/bootstrap/bootstrap.min.css`

Repetir lo mismo para JavaScript y licencias cuando corresponda.

No copiar archivos .map, versiones sin minificar ni dependencias innecesarias.

Si utilizás iconos, preferí SVG inline o una solución local que no dependa de una CDN externa.

Si decidís mantener alguna dependencia externa, identificá claramente la URL, la finalidad y la consecuencia de no tener conexión con ese proveedor.

# 10. CSS y JavaScript
Generar el código completo de:

`render-static/assets/css/styles.css`

`render-static/assets/js/main.js`

Los archivos deben contener todo el código necesario para el sitio.

El CSS debe incluir:

- Variables globales de marca.
- Estilos generales.
- Header y navegación.
- Menú responsive.
- Hero de inicio.
- Secciones de productos y servicios.
- Galerías de imágenes.
- Botones y formularios de contacto, cuando corresponda.
- Footer.
- Responsive para celulares, tablets y escritorio.
- Estados hover y focus.
- Accesibilidad.
- Animaciones moderadas.
El JavaScript debe implementar:

- Menú móvil.
- Dropdowns si se utilizan.
- Interacciones necesarias.
- Botón de volver arriba, si corresponde.
- Funcionalidades de navegación y experiencia de usuario.
No incorporar librerías para funcionalidades que puedan resolverse de manera sencilla con JavaScript nativo.

Verificar que no existan errores de JavaScript ni referencias a elementos inexistentes.

# 11. SEO y archivos estáticos
Cada página debe tener:

- Title único.
- Meta description propia.
- Un H1 principal.
- Jerarquía correcta de encabezados.
- Textos alternativos en imágenes.
- URLs descriptivas.
- Canonical cuando corresponda.
- Open Graph.
- Enlaces internos.
Generar:

- robots.txt.
- sitemap.xml.
- 404.html.
Utilizar como dominio de referencia:
[https://www.bateriaslogar.com.ar](https://www.bateriaslogar.com.ar)

Marcar en el documento cualquier configuración de dominio que deba verificarse antes del lanzamiento.

Incorporar datos estructurados JSON-LD únicamente con información que esté confirmada. No inventar direcciones, coordenadas, horarios, reseñas ni valoraciones.

Priorizar SEO local para Martínez, Zona Norte, Gran Buenos Aires y CABA, y SEO específico para las soluciones industriales.

# 12. Política de privacidad
Incluir una página de privacidad en español.

Si la política existente todavía contiene el texto predeterminado de ASP.NET, reemplazarlo por un borrador adaptado a Baterías Logar y a la Ley 25.326 de Argentina.

No inventar una razón social, domicilio legal, herramientas de seguimiento, cookies, bases de datos ni tratamientos de información que no estén confirmados.

Dejar identificados mediante marcadores claros los datos legales que todavía necesiten completarse.

# 13. Rendimiento y calidad
El sitio debe ser rápido y liviano.

Priorizar:

- Imágenes comprimidas y dimensiones apropiadas.
- Lazy loading donde corresponda.
- CSS organizado y sin reglas duplicadas.
- JavaScript sin dependencias innecesarias.
- Carga diferida de recursos no esenciales.
- HTML semántico.
- Accesibilidad.
- Buena puntuación en Core Web Vitals.
No generar animaciones excesivas ni sacrificar accesibilidad por efectos visuales.

Comprobar que todas las páginas funcionen sin depender de un servidor .NET.

# 14. Formato obligatorio del archivo Markdown
Esta es la parte más importante.

Quiero que el resultado final sea un único archivo:

`RENDER_STATIC_EXPORT.md`

No quiero que crees ningún otro archivo.

El Markdown debe estar organizado en las siguientes secciones:

## A. Resumen de la conversión
Explicar brevemente qué se convertirá y cómo funcionará la web estática.

## B. Estructura final de directorios
Mostrar el árbol completo de directorios y archivos que debo crear.

## C. Archivos de código completos
Por cada archivo de texto que deba crear, utilizar exactamente este formato:

### Archivo: `render-static/index.html`
**Acción:** Crear archivo nuevo.

**Contenido completo:**

```
CONTENIDO COMPLETO DEL ARCHIVO
```
Repetir esta estructura para TODOS los archivos necesarios.

Incluir el contenido íntegro de cada archivo:

- HTML.
- CSS.
- JavaScript.
- robots.txt.
- sitemap.xml.
- 404.html.
- Cualquier otro archivo de texto necesario.
No utilizar puntos suspensivos.
No omitir fragmentos.
No escribir "el resto del código permanece igual".
No dejar código pendiente de completar salvo datos comerciales o legales que efectivamente no estén disponibles.

Quiero poder copiar cada bloque y guardarlo directamente con el nombre indicado.

## D. Archivos existentes que debo copiar
Crear una tabla con:

Archivo original | Destino | Obligatorio | Uso
Incluir las imágenes, el favicon y las bibliotecas.

Incluir las rutas completas para que pueda encontrarlas fácilmente en Visual Studio o el Explorador de Windows.

Distinguir claramente los archivos que debo copiar de los archivos que debo crear.

No incluir el contenido binario de imágenes ni bibliotecas dentro del Markdown.

## E. Dependencias externas
Enumerar cualquier dependencia externa que utilice el sitio, con su URL y finalidad.

El objetivo es minimizar esas dependencias.

## F. Configuración de Render
Explicarme exactamente cómo crear el Static Site:

- Tipo de servicio: Static Site.
- Repositorio de GitHub.
- Branch.
- Root Directory.
- Build Command.
- Publish Directory.
El directorio de publicación debe coincidir exactamente con la carpeta que contiene los archivos HTML finales.

No configurar Docker ni comandos de arranque.

## G. Instrucciones de montaje
Explicar paso a paso cómo:

1. Crear los directorios.
2. Crear cada archivo de código.
3. Copiar las imágenes.
4. Copiar Bootstrap y las dependencias necesarias.
5. Comprobar los enlaces.
6. Probar localmente.
7. Subir los archivos a GitHub.
8. Configurar Render.

## H. Lista de validación
Crear un checklist con todas las verificaciones necesarias antes de publicar.

# 15. Restricciones absolutas de salida

- Crear únicamente `RENDER_STATIC_EXPORT.md`.
- No modificar ningún archivo del proyecto original.
- No crear físicamente la carpeta render-static.
- No crear archivos HTML, CSS o JavaScript por separado.
- No modificar Program.cs.
- No modificar el .csproj.
- No eliminar archivos.
- No ejecutar git push.
- No publicar el sitio.
- No generar un Dockerfile.
- No generar archivos de configuración para servidores dinámicos.
- No generar archivos binarios.
- No entregar solamente una explicación conceptual.
El Markdown debe ser suficientemente completo para que yo pueda construir el sitio estático manualmente, sin tener que pedirte el código faltante de ningún archivo.

**Antes de finalizar, verificá que todos los archivos mencionados en el árbol estén incluidos con su contenido completo o correctamente identificados como recursos binarios existentes que debo copiar.**

La única salida que necesito es el archivo `RENDER_STATIC_EXPORT.md` con todo el material organizado y listo para utilizar.