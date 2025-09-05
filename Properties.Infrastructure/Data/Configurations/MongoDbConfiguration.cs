using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Conventions;
using MongoDB.Bson.Serialization.IdGenerators;
using MongoDB.Bson.Serialization.Serializers;
using Properties.Domain.Entities;

namespace Properties.Infrastructure.Data.Configurations
{
    public static class MongoDbConfiguration
    {
        public static void Configure()
        {
            // Configurar convenciones globales
            var conventionPack = new ConventionPack
            {
                new CamelCaseElementNameConvention(),
                new IgnoreExtraElementsConvention(true),
                new IgnoreIfNullConvention(true)
            };
            ConventionRegistry.Register("ApplicationConventions", conventionPack, t => true);

            if (!BsonClassMap.IsClassMapRegistered(typeof(Owner)))
            {
                BsonClassMap.RegisterClassMap<Owner>(cm =>
                {
                    cm.AutoMap();
                    cm.MapIdMember(c => c.Id)
                      .SetIdGenerator(CombGuidGenerator.Instance)
                      .SetSerializer(new GuidSerializer(BsonType.String));
                    cm.MapMember(c => c.Name).SetElementName("name");
                    cm.MapMember(c => c.Address).SetElementName("address");
                    cm.MapMember(c => c.Photo).SetElementName("photo");
                    cm.MapMember(c => c.BirthDate).SetElementName("birthDate");
                    cm.MapMember(c => c.CreatedAt).SetElementName("createdAt");
                    cm.MapMember(c => c.UpdatedAt).SetElementName("updatedAt");
                });
            }

            if (!BsonClassMap.IsClassMapRegistered(typeof(Property)))
            {
                BsonClassMap.RegisterClassMap<Property>(cm =>
                {
                    cm.AutoMap();
                    cm.MapIdMember(c => c.Id)
                      .SetIdGenerator(CombGuidGenerator.Instance)
                      .SetSerializer(new GuidSerializer(BsonType.String));
                    cm.MapMember(c => c.Name).SetElementName("name");
                    cm.MapMember(c => c.Address).SetElementName("address");
                    cm.MapMember(c => c.Price).SetElementName("price");
                    cm.MapMember(c => c.CodeInternal).SetElementName("codeInternal");
                    cm.MapMember(c => c.Year).SetElementName("year");
                    cm.MapMember(c => c.OwnerId).SetElementName("ownerId")
                      .SetSerializer(new GuidSerializer(BsonType.String));
                    cm.MapMember(c => c.CreatedAt).SetElementName("createdAt");
                    cm.MapMember(c => c.UpdatedAt).SetElementName("updatedAt");
                });
            }

            if (!BsonClassMap.IsClassMapRegistered(typeof(PropertyImage)))
            {
                BsonClassMap.RegisterClassMap<PropertyImage>(cm =>
                {
                    cm.AutoMap();
                    cm.MapIdMember(c => c.Id)
                      .SetIdGenerator(CombGuidGenerator.Instance)
                      .SetSerializer(new GuidSerializer(BsonType.String));
                    cm.MapMember(c => c.IdProperty).SetElementName("idProperty")
                      .SetSerializer(new GuidSerializer(BsonType.String));
                    cm.MapMember(c => c.File).SetElementName("file");
                    cm.MapMember(c => c.Enabled).SetElementName("enabled");
                    cm.MapMember(c => c.CreatedAt).SetElementName("createdAt");
                    cm.MapMember(c => c.UpdatedAt).SetElementName("updatedAt");
                });
            }

            if (!BsonClassMap.IsClassMapRegistered(typeof(PropertyTrace)))
            {
                BsonClassMap.RegisterClassMap<PropertyTrace>(cm =>
                {
                    cm.AutoMap();
                    cm.MapIdMember(c => c.Id)
                      .SetIdGenerator(CombGuidGenerator.Instance)
                      .SetSerializer(new GuidSerializer(BsonType.String));
                    cm.MapMember(c => c.DateSale).SetElementName("dateSale");
                    cm.MapMember(c => c.Name).SetElementName("name");
                    cm.MapMember(c => c.Value).SetElementName("value");
                    cm.MapMember(c => c.Tax).SetElementName("tax");
                    cm.MapMember(c => c.IdProperty).SetElementName("idProperty")
                      .SetSerializer(new GuidSerializer(BsonType.String));
                    cm.MapMember(c => c.CreatedAt).SetElementName("createdAt");
                    cm.MapMember(c => c.UpdatedAt).SetElementName("updatedAt");
                });
            }
        }
    }
}