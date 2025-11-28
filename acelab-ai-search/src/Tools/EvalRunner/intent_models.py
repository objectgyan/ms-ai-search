from typing import List, Optional, Literal
from pydantic import BaseModel, Field, ConfigDict

class PerformanceConstraint(BaseModel):
    name: str
    operator: Literal['<=', '>=', '<', '>']
    value: float

class IntentEntities(BaseModel):
    application: List[str] = []
    material: List[str] = []
    glazing: Optional[str] = None
    manufacturer: List[str] = []
    codes: List[str] = []
    location: Optional[str] = None
    performance: List[PerformanceConstraint] = []

class IntentResult(BaseModel):
    categories: List[str] = []
    subcategories: List[str] = []
    entities: IntentEntities = IntentEntities()
    is_generic: bool = Field(False, alias="isGeneric")
    model_config = ConfigDict(populate_by_name=True)

class ProductResult(BaseModel):
    product_id: int
    product_name: str
    product_subname: Optional[str] = None
    url_slug: Optional[str] = None
    company_id: Optional[int] = None
    categories: Optional[str] = None
    masterformat_number: Optional[str] = None
    masterformat_name: Optional[str] = None
    attribute_options: Optional[str] = None
    metric_values: Optional[str] = None
    product_text: Optional[str] = None
    score: float = 0.0

class CategoryBucket(BaseModel):
    category: str
    subcategory: Optional[str] = None
    results: List[ProductResult] = []

class ProductSearchResponse(BaseModel):
    intent: IntentResult
    is_generic: bool = Field(..., alias="isGeneric")
    categories: List[str]
    subcategories: List[str]
    buckets: List[CategoryBucket] = []
    model_config = ConfigDict(populate_by_name=True)
