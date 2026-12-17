# Guía para desplegar este repositorio como Static Site en Render

## 1. Qué se va a publicar

Este repositorio ya contiene la versión estática dentro de `static/`. Render debe servir esa carpeta tal cual: no hay que generar otra carpeta llamada `render-static`, reconstruir las páginas ni ejecutar el proyecto ASP.NET.

La carpeta `static/` contiene las páginas HTML independientes, CSS, JavaScript del navegador, imágenes, favicon, Bootstrap local, `robots.txt`, `sitemap.xml` y `404.html`. Las rutas públicas incluyen:

- `/`
- `/empresa/`
- `/contacto/`
- `/privacidad/`
- `/soluciones/automotores/`
- `/soluciones/motocicletas/`
- `/soluciones/industriales/`
- `/soluciones/ciclo-profundo/`
- `/servicios/revision-carga-y-asesoramiento/`
- `/servicios/instalacion-a-domicilio/`

La página de privacidad está en `/privacidad/`; no cambies sus enlaces a la ruta `/privacy` del proyecto Razor.

## 2. Qué conservar y qué no eliminar

**No hace falta eliminar archivos para desplegar el sitio estático.** Render publicará únicamente el contenido de `static/` porque se configurará `Publish Directory` como `static`. Los archivos ubicados fuera de esa carpeta no formarán parte del sitio público.

Conservá:

- `static/` completo, con todas sus subcarpetas.
- `BateriasLogar/`, `BateriasLogar.sln` y `Dockerfile` si querés preservar la versión ASP.NET del proyecto. El servicio estático de Render no ejecutará ni publicará esos archivos.
- `RENDER_STATIC_EXPORT.md` si querés guardar estas instrucciones en GitHub.

No uses el `Dockerfile` ni configures un Web Service para esta publicación. No es necesario borrar el proyecto .NET, instalar Node.js ni mover los archivos de `static/` a la raíz del repositorio.

La carpeta de Bootstrap contiene variantes y mapas de fuentes adicionales. Las páginas cargan `bootstrap.min.css` y `bootstrap.bundle.min.js`; dejar el resto en el repositorio no impide ni cambia el despliegue. Para evitar errores por eliminar un recurso que luego se referencia, no limpies esos archivos antes del primer despliegue.

## 3. Estructura existente que Render debe publicar

```text
static/
├── index.html
├── 404.html
├── favicon.ico
├── robots.txt
├── sitemap.xml
├── empresa/
│   └── index.html
├── contacto/
│   └── index.html
├── privacidad/
│   └── index.html
├── soluciones/
│   ├── automotores/
│   │   └── index.html
│   ├── ciclo-profundo/
│   │   └── index.html
│   ├── industriales/
│   │   └── index.html
│   └── motocicletas/
│       └── index.html
├── servicios/
│   ├── instalacion-a-domicilio/
│   │   └── index.html
│   └── revision-carga-y-asesoramiento/
│       └── index.html
└── assets/
    ├── css/
    │   ├── components.css
    │   └── styles.css
    ├── img/
    │   ├── bateriauno.jpg
    │   ├── categorias-800.jpg
    │   ├── cicloprofundo-800.jpg
    │   ├── local-1000.jpg
    │   ├── logo_logar.png
    │   └── traccion-800.jpg
    ├── js/
    │   └── main.js
    └── vendor/
        └── bootstrap/
            ├── LICENSE
            └── dist/
                ├── css/   (Bootstrap local, incluyendo bootstrap.min.css)
                └── js/    (Bootstrap local, incluyendo bootstrap.bundle.min.js)
```

No crees esta estructura de nuevo si ya está presente. Antes de desplegar, confirmá que todos los archivos del árbol estén dentro de `static/` y que los cambios que quieras publicar estén guardados.

## 4. Recursos y referencias

Los recursos gráficos ya están copiados a `static/assets/img/`. Sus originales en el proyecto ASP.NET son:

| Archivo que se publica | Origen en el proyecto | Uso |
|---|---|---|
| `static/assets/img/logo_logar.png` | `BateriasLogar/wwwroot/img/logo_logar.png` | Logotipo de navegación y metadatos |
| `static/assets/img/bateriauno.jpg` | `BateriasLogar/wwwroot/img/bateriauno.jpg` | Automotores y secciones de servicios |
| `static/assets/img/categorias-800.jpg` | `BateriasLogar/wwwroot/img/opt/categorias-800.jpg` | Motocicletas |
| `static/assets/img/cicloprofundo-800.jpg` | `BateriasLogar/wwwroot/img/opt/cicloprofundo-800.jpg` | Ciclo profundo |
| `static/assets/img/local-1000.jpg` | `BateriasLogar/wwwroot/img/opt/local-1000.jpg` | Inicio y empresa |
| `static/assets/img/traccion-800.jpg` | `BateriasLogar/wwwroot/img/opt/traccion-800.jpg` | Aplicaciones industriales |
| `static/favicon.ico` | `BateriasLogar/wwwroot/favicon.ico` | Ícono de las pestañas del navegador |

Bootstrap también está copiado en `static/assets/vendor/bootstrap/`. Las páginas usan:

- `static/assets/vendor/bootstrap/dist/css/bootstrap.min.css`
- `static/assets/vendor/bootstrap/dist/js/bootstrap.bundle.min.js`
- `static/assets/vendor/bootstrap/LICENSE`

No copies jQuery ni los paquetes de validación del proyecto .NET: la versión estática no los necesita. El código de navegación propio está en `static/assets/js/main.js`.

## 5. Probar antes de subir

1. Abrí PowerShell en la carpeta raíz del repositorio, donde están `BateriasLogar.sln` y `static/`.
2. Ejecutá:

   ```powershell
   python -m http.server 8080 --bind 127.0.0.1 --directory .\static
   ```

3. Abrí `http://127.0.0.1:8080/`.
4. Probá las páginas de la sección 1 y verificá imágenes, favicon, estilos, enlaces, menú móvil, WhatsApp y email. Probá también una ruta inexistente para revisar `404.html`.
5. Detené el servidor local con `Ctrl+C`.

Si `python` no está disponible, instalá Python o usá otro servidor local de archivos estáticos. No abras los HTML con doble clic: algunas rutas comienzan con `/` y necesitan un servidor HTTP local para probarse como en Render.

## 6. Guardar y subir los archivos a GitHub

El repositorio remoto detectado es `https://github.com/ignacioDanGarcia/BateriasLogar.git` y la rama actual es `main`. Render solo podrá desplegar los cambios que estén guardados y subidos a GitHub.

1. Revisá qué archivos cambiaron:

   ```powershell
   git status --short
   ```

2. Agregá la carpeta estática y, si querés versionar esta guía, el Markdown. No agregues `prompt.md` salvo que también quieras conservarlo en el repositorio:

   ```powershell
   git add static RENDER_STATIC_EXPORT.md
   git status --short
   ```

3. Confirmá que la lista preparada para el commit sea la esperada. Luego creá el commit y subilo a `main`:

   ```powershell
   git commit -m "Prepare static site for Render"
   git push origin main
   ```

Estos comandos son para ejecutarlos cuando estés listo; esta guía no realiza commits ni sube archivos.

## 7. Crear el Static Site en Render y conectarlo a GitHub

1. Iniciá sesión en [Render Dashboard](https://dashboard.render.com/).
2. Si GitHub todavía no está conectado, autorizá a Render para acceder al repositorio `ignacioDanGarcia/BateriasLogar`. Concedé acceso a ese repositorio cuando la interfaz lo permita.
3. En Render, elegí **New + → Static Site**. No elijas **Web Service**, Docker ni un servicio .NET.
4. Seleccioná el repositorio `ignacioDanGarcia/BateriasLogar`.
5. Completá la configuración:

   | Campo | Valor |
   |---|---|
   | Name | `bateriaslogar-static` (o un nombre disponible) |
   | Branch | `main` |
   | Root Directory | Dejar vacío, para usar la raíz del repositorio |
   | Build Command | Si Render permite dejarlo vacío, no hace falta ejecutar un build. Si exige un comando, usar `echo "No build step required"` |
   | Publish Directory | `static` |
   | Auto-Deploy | Activado, para desplegar los nuevos commits de `main` |

   **Importante:** no pongas `static` simultáneamente en `Root Directory` y `Publish Directory`. La configuración recomendada deja vacío `Root Directory` y usa `static` como `Publish Directory`.

   Si preferís establecer `Root Directory` como `static`, entonces `Publish Directory` debe ser `.`. Usá solo una de esas dos configuraciones; la tabla anterior es la más sencilla para este repositorio.

6. Elegí **Create Static Site** / **Deploy Static Site**. No configures un comando de inicio, puerto, runtime, variables de entorno ni Docker.
7. Esperá a que el primer deploy termine correctamente. Abrí la URL `onrender.com` que Render muestra y comprobá las páginas, recursos y enlaces.
8. En deploys posteriores, al subir un commit a `main`, Render volverá a publicar automáticamente la carpeta `static/`.

Documentación oficial: [Render Static Sites](https://render.com/docs/static-sites).

## 8. Asociar el dominio propio

El HTML, `robots.txt` y `sitemap.xml` están preparados con `https://www.bateriaslogar.com.ar` como dominio canónico.

1. En el Static Site, abrí **Settings → Custom Domains** y agregá `www.bateriaslogar.com.ar`.
2. Si también querés que funcione el dominio sin `www`, agregá `bateriaslogar.com.ar` como dominio adicional.
3. Render mostrará los registros DNS exactos que debés crear en el proveedor donde administrás el dominio. Copiá esos valores tal como aparecen en Render; no adivines direcciones IP ni registros.
4. Esperá la verificación DNS y el certificado TLS de Render. Puede tardar mientras se propagan los DNS.
5. En Settings, dejá `www.bateriaslogar.com.ar` como dominio principal o configurá la redirección al dominio principal según las opciones disponibles.
6. Revisá que ambos dominios abran el sitio por HTTPS y que el principal coincida con los enlaces canónicos y el sitemap.

Documentación oficial: [Custom Domains en Render](https://render.com/docs/custom-domains).

## 9. Lista final de comprobación

- [ ] Render está configurado como **Static Site**, no como Web Service.
- [ ] Repositorio conectado: `ignacioDanGarcia/BateriasLogar`.
- [ ] Rama configurada: `main`.
- [ ] `Root Directory` está vacío y `Publish Directory` es `static`.
- [ ] No hay Docker ni comando de inicio configurado.
- [ ] El deploy terminó sin errores.
- [ ] Inicio, empresa, contacto, privacidad, soluciones y servicios abren correctamente.
- [ ] CSS, imágenes, favicon y JavaScript cargan; el menú móvil funciona.
- [ ] Enlaces internos, WhatsApp, correo y página `404.html` funcionan.
- [ ] `https://www.bateriaslogar.com.ar/robots.txt` y `/sitemap.xml` son accesibles.
- [ ] Dominio personalizado y HTTPS aparecen verificados en Render.
- [ ] El dominio canónico coincide con el dominio publicado.
