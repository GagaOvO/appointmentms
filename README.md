# APMS API

## Description

Appointment Management System  API.

## Mail confirmation
Make sure to  run the project in docker with the docker-compose file for the mail confirmation of appointments to work

## Queries for Interaction

### Roles  (Mandatory for Auth to work)
-- INSERT INTO public."Roles"
--VALUES ('dd63a27c-33da-470c-ae6d-07e4fc22163a','GUEST','GUEST','dc7f4d01-7792-4858-a291-a9b36a347177')
--VALUES ('ba2c80cc-4de2-4230-af1c-0ef031bea86c','ADMIN','ADMIN','ea0516e3-b581-477e-9d4f-3a61de3bcc07')
--VALUES ('a7347369-f3e9-42d2-834c-9441c37bfdc7','STAFF','STAFF',0ece8aa7-dab1-4658-b258-86cdf37407e1')

### Services
-- INSERT INTO public."Services"
--VALUES ('05e8d0f1-7ee2-40ac-816d-3c255ce76d8c','Sauna')
--VALUES ('87131004-6ede-44f0-9d33-efa870da5766','Body Massage')
--VALUES ('e8d969b0-567f-44da-9a19-44490b2c4428','Yoga','STAFF')

### Branches
-- INSERT INTO public."Branches"
--VALUES ('3fa85f64-5717-4562-b3fc-2c963f66afa6','Downtown Branch')
--VALUES ('51dc48e5-fec9-4762-bea3-104b5a145829','CHIC Mall Branch')
--VALUES ('a7104018-9bc0-4ac8-8754-69287cc22180','Kacyiru Branch')

### OfferedServicesBranches
-- INSERT INTO public."OfferedServicesBranches"
--VALUES ('4c94488d-25bc-4323-9489-1c0d684da458','51dc48e5-fec9-4762-bea3-104b5a145829','87131004-6ede-44f0-9d33-efa870da5766')
--VALUES ('33f700db-333a-4efa-8d0f-9ab37a8c0668','51dc48e5-fec9-4762-bea3-104b5a145829','05e8d0f1-7ee2-40ac-816d-3c255ce76d8c')