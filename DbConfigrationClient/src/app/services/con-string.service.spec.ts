import { TestBed } from '@angular/core/testing';

import { ConStringService } from './con-string.service';

describe('ConStringService', () => {
  let service: ConStringService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(ConStringService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
