# Proyecto Final Sonido
### Julián Serrano Chacón – Pablo Marcos Serrano

Hemos sonorizado un pequeño pseudojuego en el que te puedes mover entre un bosque y una jungla.

## Bosque

### Pájaros

Los pájaros del bosque siguen un esquema de multiinstrumento de FMOD que permite que se lanzen varios audios a la vez con una mezcla de cantos y algún aleteo. Todos los tracks del scatter instrument tienen una pequeña variación de pìtch para evitar la repetitividad.

Además de los pájaros por defecto que comparte con la jungla, tiene a un pájaro carpintero y a un cuervo.

### Cueva

Para hacer la cueva hemos tenido que añadir un plugin extra a Unity que nos simplificaba manejar el reverb del audio. El audio genera un reverb adecuado para pasos e incluso ecos de los pájaros en algunos puntos. A pesar de eso, no hemos conseguido que la música tenga reverb, a pesar de probar varias formas de hacerlo.

## Jungla

### Pájaros

Los pájaros de la jungla tienen un sitema de eventos idénticos a los pájaros del bosque, pero son diferentes, en tanto en cuanto a que añaden algunos pájaros más tropicales que tienen una prioridad algo superior al resto. 

### Cascada

Para hacer la cascada hemos usado una mezcla similar a lo visto en la práctica 5, excepto que lo hemos aplicado directamente en FMOD. Tenemos varios pistas de audio con los diferentes sonidos que produce la cascada, y manejamos el volumen de cada pista que producen en función de la distancia del jugador a esta.

## Otas sonorizaciones

### Pasos

Hemos tenido tres superficies diferentes por las que puedes caminar: una zona con hojas de la jungla, una zona de tierra en el bosque, y una zona mojada al lado de la cascada. 

Para montar estos eventos, hemos colocado un evento de FMOD con al menos tres muestras diferentes de pasos para cada tipo de superficie y creado tres multi-instrumentos siguiendo una idea parecida a la seguida en la práctica 7. 

### Música

Para la música hemos usado tracks que se compusieron para la asignatura de MUS. 

Tenemos emisores localizados dentro de la escena, pero limitamos su espacialización a ser una espacialización por distancia pero con sonido mono. Además, hemos hecho que su distancia mínima y máxima sea cercana para tener rolloff solo cuando salgamos de la zona.

## Referencias

### Assets usados

Hemos usado assets visuales gratuitos de la tienda de Unity.

Para assets sonoros hemos sacado muestras de diversos bancos online como pixabay o mixkit, entre otros.

### Música usada

https://github.com/JulianSerranoChacon/Leadmotivs-final-project