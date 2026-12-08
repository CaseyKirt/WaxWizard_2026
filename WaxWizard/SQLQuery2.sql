select * from GeoCode where city='St. Michael' and StateNameShort='MN'

SELECT TOP(1) [g].[Id], [g].[City], [g].[Latitude], [g].[Longitude], [g].[StateNameFull], [g].[StateNameShort], [g].[TimeZone], [g].[WXOffice], [g].[WXStation], [g].[ZipCode]
FROM [GeoCode] AS [g]
WHERE UPPER([g].[City]) = 'Bloomington' AND UPPER([g].[StateNameShort]) = 'MN'