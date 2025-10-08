## Oracle XE

` cat /opt/oracle/oradata/dbconfig/XE/tnsnames.ora `

` sqlplus / as sysdba `

` ALTER SYSTEM SET SEC_CASE_SENSITIVE_LOGON = FALSE; `

```markdown
Data Source=(DESCRIPTION=(ADDRESS_LIST=(ADDRESS=(PROTOCOL=TCP)(HOST=localhost)(PORT=1521)))(CONNECT_DATA=(SERVER=DEDICATED)(SERVICE_NAME=XE)));User Id=SYSTEM; Password=toilavinhdev;Connection Lifetime=600;Connection Timeout=60;"
```


## Configure

### Enable Supplemental Logging

sqlplus / as sysdba

https://hevodata.com/learn/debezium-connector-for-oracle

