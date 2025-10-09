# oracle-debezium-connector

## Oracle XE

` cat /opt/oracle/oradata/dbconfig/XE/tnsnames.ora `

```markdown
Data Source=(DESCRIPTION=(ADDRESS_LIST=(ADDRESS=(PROTOCOL=TCP)(HOST=localhost)(PORT=1521)))(CONNECT_DATA=(SERVER=DEDICATED)(SERVICE_NAME=XE)));User Id=SYSTEM; Password=toilavinhdev;Connection Lifetime=600;Connection Timeout=60;"
```

## Configure Oracle

See [setup-oracle.sql](./setup-oracle.sql)


## Configure RabbitMQ

VIRTUAL HOST = /

Create exchange ecommerce.debezium.ECOMMERCE_USER.PRODUCT

## Configure Debezium Server
See [debezium.properties](./debezium.properties)