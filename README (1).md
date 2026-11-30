# Pathfinding en Unity con NavMesh

Taller de ISWZ3411 Desarrollo de Videojuegos (UDLA) — Alexander Vinueza.

Ejemplo en C# de un enemigo que persigue al jugador con `NavMeshAgent` (Unity 6, paquete AI Navigation).

## Uso
1. Instalar el paquete **AI Navigation** (Package Manager).
2. Agregar un **NavMesh Surface** al suelo y pulsar **Bake**.
3. En el enemigo: componente **NavMesh Agent** + script `EnemigoPersecucion`; asignar el campo `jugador`.
4. El enemigo debe empezar sobre la zona azul del NavMesh.

El script no recalcula la ruta cada fotograma, sino cada `intervaloRecalculo` segundos.

En el proyecto *Caranqui FPS* la misma lógica se hizo con nodos de Visual Scripting (`SetDestination`).
