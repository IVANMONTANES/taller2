## ¿Cuál de estas relaciones considera que se realiza por composición y cuál por agregación?
la cadeteria tiene uno o mas cadetes, es decir la relacion entre la clase cadeteria y cadete es por agregacion

cadete tiene uno o mas pedidos, es decir la relacion entre la clase cadete y la clases pedidos es por agregacion.

cliente forma parte del pedido, es decir la relacion entre el cliente y el pedido es por composicion.

## ¿Qué métodos considera que debería tener la clase Cadetería y la clase Cadete?

### Cadeteria
- un metodo para mostrar los datos de la cadeteria, es decir el nombre de la misma y su telefono.
- un metodo para mostrar el listado de cadetes.

### Cadete
- un metodo para mostrar sus datos, es decir su id, nombre, direccion y telefono.
- un metodo para mostrar su listado de pedidos.
- un metodo para indicar el numero de pedidos despachados y el numero de pedidos asignados

## Teniendo en cuenta los principios de abstracción y ocultamiento, que campos, propiedades y métodos deberían ser públicos y cuáles privados.

### cadeteria
tanto el nombre,telefono, y listado de cadetes deberian ser todos privados, pues no queremos que pueden modificarse, luego los metodos nombrados en el anterior apartada deberian ser publicos.

### Cadete
tanto el id, nombre, direccion, telefono y listado de pedidos deberian ser privados, pues no queremos modificarlos, luego la lista deberia tener su setter para poder acceder a la misma y modificar el listado de pedidos, los metodos publicos para poder acceder a ellos

### pedidos
Nro, y cliente deberian ser privados para no poder modificarlos, luego la observacion y el estado tambien deben ser privados pero con setrters para poder modificar su valor. los metodos deberian ser publicos para poder acceder a ellos.

### cliente
todo sus atributos privados.

## ¿Cómo diseñaría los constructores de cada una de las clases?

### cadeteria
unicamente 2 constructores, uno con nombre string, telefono string y listado de cadetes, y otro con nombre string, telefono double y listado de cadetes

### cadete
un constructor con id int, nombre string, direccion string, telefono string y listado de pedidos.
otro constructor con id string, nombre string, direccion string, telefono string y listado de pedidos.
otro constructor con id string, nombre string, direccion string, telefono double y listado de pedidos.

### Pedidos
un constructor con Nro string, obs string, cliente, estado string
un constructor con nro string, obs string, cliente, estado int 
un constructor con nro double, obs string, cliente, estado int
un constructor con nro double, obs string, cliente, estado char

### cliente
un constructor con nombre string, direccion string, telefono string, datosReferenciaDireccion string.
un constructor todo igual pero con el telefono un double.

## ¿Se le ocurre otra forma que podría haberse realizado el diseño de clases?
### cadeteria
- podrian agregarse mas datos como la direccion de la cadeteria por ejemplo.

### cadete
- cambiaria el listado de pedidos para que  solo fuese un listado de pedidos activos, es decir pedidos no despachados, y agregaria un atributo para contar la cantidad de pedidos despachados, esto con el objetivo de que al listar los pedidos solo salgan los no despachados y usar el nuevo atributo para calcular cuanto hay que pagarle al cadete de forma mas sencilla.

### pedidos
- podrian agregarse cosas como el costo del pedido.

### cliente
- no cambiaria nada




