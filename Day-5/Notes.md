### DTOs and Domain models.

DTOs are the data transfer objects, which receive from clien and maps to the domine model vice- verca, in some cases user not need some of the informations for Domine side , so we filter those values and transfer.

```
./Models
	-> ./DTOs
	-> ./Domain
```

AutoMapper is used to map automatically the [DTOs -> Domine models] (vice - verca).
